using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SendEvent : MonoBehaviour
{

    public Button button;

    public void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => {

            EventTest eventTest = new EventTest();
            eventTest.name = "hellow  world";
            eventTest.age = 35;
            //有参数传递
            EventListenerManager.SendMessage<EventTest>(eventTest);
            //无参数传递
            EventListenerManager.SendMessage<EventTest01>();
            //有参数类传递
            EventTest02 eventTest02 = new EventTest02();
            SendChild sendChild = new SendChild();
            sendChild.des = "有参数类 des 传递";
            eventTest02.child = sendChild;
            EventListenerManager.SendMessage<EventTest02>(eventTest02);
        });
    }

}

public class SendChild
{
    public string des;

}