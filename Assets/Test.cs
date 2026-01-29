
using System;
using UnityEngine;
using UnityEngine.UI;
public class Test : MonoBehaviour
{
    public Text txt;
    public Text txt01;

    public Text txt02;

    public Text txt03;
    void Start()
    {
        EventListenerManager.AddEvent<EventTest>(ListenerEventTest);
        EventListenerManager.AddEvent<EventTest01>(ListenerEventTest01);
        EventListenerManager.AddEvent<EventTest02>(ListenerEventTest02);
    }

    private void ListenerEventTest02(EventTest02 test)
    {
        txt03.text = test.child.des;
    }

    private void ListenerEventTest(EventTest test)
    {
        txt.text = $" 有参数传递  名字 = {test.name}";
        txt01.text = $"有参数传递  年龄 = {test.age}";
    }

    private void ListenerEventTest01(EventTest01 test)
    {
        txt02.text = "无参数传递 你好世界";
    }


    public void OnDestroy()
    {
        EventListenerManager.Remove<EventTest>(ListenerEventTest);
        EventListenerManager.Remove<EventTest01>(ListenerEventTest01);
        EventListenerManager.Remove<EventTest02>(ListenerEventTest02);
    }

}
