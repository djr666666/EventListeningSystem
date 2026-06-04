using System;
using System.Collections.Generic;
using UnityEngine;

public class EventListenerManager
{
    // 用 Type 直接做 key，避免 typeof(T).GetHashCode() 不同类型哈希碰撞导致事件串台。
    // 若项目里没有别处直接访问 _listeners，可把 public 改成 private 更安全。
    public static readonly Dictionary<Type, List<object>> _listeners = new Dictionary<Type, List<object>>();

    public static void AddEvent<T>(Action<T> handle)
    {
        if (handle == null) return;

        Type eventId = typeof(T);
        if (!_listeners.TryGetValue(eventId, out var list))
        {
            list = new List<object>();
            _listeners.Add(eventId, list);
        }

        if (!list.Contains(handle))
            list.Add(handle);
        else
            Debug.LogWarning("该事件已经注册++" + typeof(T).FullName);
    }

    public static void SendMessage<T>(T obj)
    {
        if (!_listeners.TryGetValue(typeof(T), out var list) || list.Count == 0)
            return;

        // 快照遍历：防止某个 handler 在回调里 AddEvent/Remove 同类型事件，
        // 改动正在遍历的列表，导致漏调或越界。
        var snapshot = list.ToArray();
        for (int i = 0; i < snapshot.Length; i++)
        {
            var action = snapshot[i] as Action<T>;
            if (action == null) continue;

            // 隔离：单个监听器抛异常时只记录日志，不中断其他监听器、不冒泡连累调用方。
            try
            {
                action(obj);
            }
            catch (Exception e)
            {
                Debug.LogError($"[EventListenerManager] 事件 {typeof(T).Name} 监听器异常: {e}");
            }
        }
    }

    public static void SendMessage<T>()
    {
        SendMessage<T>(default(T));
    }

    public static void Remove<T>(Action<T> handle)
    {
        if (handle == null) return;

        if (_listeners.TryGetValue(typeof(T), out var list))
            list.Remove(handle);
    }

    public static void RemoveAll()
    {
        _listeners.Clear();
    }
}
