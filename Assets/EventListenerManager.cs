using System;
using System.Collections.Generic;
using UnityEngine;

public class EventListenerManager
{
    public static readonly Dictionary<int, List<object>> _listeners = new Dictionary<int, List<object>>();

    public static void AddEvent<T>(Action<T> handle)
    {
        int eventId = typeof(T).GetHashCode();
        if (!_listeners.ContainsKey(eventId))
        {
            _listeners.Add(eventId, new List<object>());
        }
        if (!_listeners[eventId].Contains(handle))
            _listeners[eventId].Add(handle);
        else
        {
            Debug.LogWarning("该事件已经注册++" + handle.GetType().FullName);
        }

    }

    public static void SendMessage<T>(T obj)
    {
        int eventId = typeof(T).GetHashCode();
        if (_listeners.ContainsKey(eventId))
        {
            for (int i = 0; i < _listeners[eventId].Count; i++)
            {
                Action<T> action = _listeners[eventId][i] as Action<T>;
                if (action != null) action(obj);
            }
        }
    }

    public static void SendMessage<T>()
    {
        int eventId = typeof(T).GetHashCode();
        if (_listeners.ContainsKey(eventId))
        {
            for (int i = 0; i < _listeners[eventId].Count; i++)
            {
                Action<T> action = _listeners[eventId][i] as Action<T>;
                if (action != null) action(default(T));
            }
        }
    }

    public static void Remove<T>(Action<T> handle)
    {
        int eventId = typeof(T).GetHashCode();
        if (_listeners.ContainsKey(eventId))
        {
            _listeners[eventId].Remove(handle);
        }
    }

    public static void RemoveAll()
    {
        _listeners.Clear();
    }

}
