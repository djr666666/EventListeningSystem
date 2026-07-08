



public class EventTest
{
    public string name;
    public int age;
}

public class EventTest01
{ 


}

public class EventTest02
{
   public SendChild child;

}

//你也可以这么干 根据大型功能在外头包裹一层
//send 就可以这么发   EventManager.SendMessage(new BattleEventDefine.OnPlayerTurnStart { Unit = unit });
//接收  EventManager.AddEvent<BattleEventDefine.OnPlayerTurnStart>(OnPlayerTurnStart);
public class BattleEventDefine
{
    /// <summary>
    /// 轮到玩家行动，通知 UI 刷新立绘和技能按钮
    /// </summary>
    public class OnPlayerTurnStart
    {
        public BattleUnit Unit;
    }
}

