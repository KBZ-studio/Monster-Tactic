using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MsgPing : MsgBase//主动发送的心跳协议
{
    public MsgPing() { protoName = "MsgPing"; }
}
public class MsgPong : MsgBase//被动发送的心跳协议
{
    public MsgPong() { protoName = "MsgPong"; }
}
public class MsgRoomName : MsgBase
{
    public MsgRoomName() { protoName = "MsgRoomName"; }
    public string roomName = My.roomName;
}
public class MsgPlayer : MsgBase//玩家信息协议
{
    public MsgPlayer() { protoName = "MsgPlayer"; type = MsgType.State; }
    public Player player = new Player
    {
        name = My.name,
        id = My.id,
        state = My.State,
        score = My.Score,
        winStreak = My.WinStreak,
        turnTime = DuelConfig.turnTime,
        startEnergy = DuelConfig.startEnergy,
        startCash = DuelConfig.startCash,
        exHomeHP = DuelConfig.exHomeHP
    };
    public bool join = true;//进房间还是离开房间。在P2P里用来判断是刚进lob还是之前已经在lob里
    public bool self = false;//获取S端分配的ID时判断
    public float version = GameManager.version;
    public int maxClient = -1;//客户端同步玩家上限时使用
}
public class MsgState : MsgBase//玩家状态
{
    public MsgState() { protoName = "MsgState"; type = MsgType.State; }
    public PlayState state;
    public int turnTime = DuelConfig.turnTime;
    public int startEnergy = DuelConfig.startEnergy;
    public int startCash = DuelConfig.startCash;
    public int exHP = DuelConfig.exHomeHP;
    public int score = My.Score;
    public int winStreak = My.WinStreak;
    public string password = "";
}
public class MsgMail : MsgBase//系统消息
{
    public MsgMail() { protoName = "MsgMail"; type = MsgType.Oper; }
    public string message;
    public HostAct act = HostAct.NoAct;
}
public class MsgChat : MsgBase//对话框消息
{
    public MsgChat() { protoName = "MsgChat"; type = MsgType.Chat; }
    public string message;
}
public class MsgLook : MsgBase//旁观
{
    public MsgLook() { protoName = "MsgLook"; type = MsgType.Oper; }
    public ulong targetID;
}
public class MsgSitu : MsgBase//场上情况
{
    public MsgSitu() { protoName = "MsgSitu"; type = MsgType.State; }
    public Situation situ;//单独初始化，不然容易报错
}
public class MsgJoin : MsgBase//加入对战
{
    public MsgJoin() { protoName = "MsgJoin"; type = MsgType.Oper; }
    public ulong targetID;
    public Group group = My.MyGroup;
    public HomeSkill homeSkill = My.MyHomeSki;
    public string asName = My.MyAsName;
}
public class MsgDuel : MsgBase//开始对战
{
    public MsgDuel() { protoName = "MsgDuel"; type = MsgType.Oper; }
    public ulong targetID;
    public int position;
    public int firstPosition;
    public List<Item> randomList = new List<Item>();
    public Group group = My.MyGroup;
    public HomeSkill homeSkill = My.MyHomeSki;
    public string asName = My.MyAsName;
}
public class MsgMatch : MsgBase//用于匹配模式传递对战信息
{
    public MsgMatch() { protoName = "MsgMatch"; type = MsgType.Oper; }
    public ulong targetID;
    public int position;
    public int firstPosition;
    public int score;//对手的信息不能用GetLobbyMemberData获取，有可能来不及
    public int winStreak;
    public List<Item> randomList = new List<Item>();
    public Group group = My.MyGroup;
    public HomeSkill homeSkill = My.MyHomeSki;
    public string asName = My.MyAsName;
}
public class MsgSummon : MsgBase
{
    public MsgSummon() { protoName = "MsgSummon"; type = MsgType.Duel; }
    public string bmName;//怪兽的名字
    public int IndexX;
    public int IndexY;
}
public class MsgSkill : MsgBase
{
    public MsgSkill() { protoName = "MsgSkill"; type = MsgType.Duel; }
    public Skill skill;
    public int sourceX;
    public int sourceY;
    public List<Coord> coords = new List<Coord>();
}
public class MsgHSkill : MsgBase
{
    public MsgHSkill() { protoName = "MsgHSkill"; type = MsgType.Duel; }
    public HomeSkill homeSkill;
    public List<Coord> coords = new List<Coord>();
}
public class MsgTurnEnd : MsgBase
{
    public MsgTurnEnd() { protoName = "MsgTurnEnd"; type = MsgType.Duel; }
    public int nextPos;
}
public class MsgItBuy : MsgBase//购买物品
{
    public MsgItBuy() { protoName = "MsgItBuy"; type = MsgType.Duel; }
    public Item item;
}
public class MsgItRef : MsgBase//刷新商品
{
    public MsgItRef() { protoName = "MsgItRef"; type = MsgType.Duel; }
}
public class MsgItComb : MsgBase//组合物品
{
    public MsgItComb() { protoName = "MsgItComb"; type = MsgType.Duel; }
    public Item item;
}
public class MsgItUse : MsgBase//使用物品
{
    public MsgItUse() { protoName = "MsgItUse"; type = MsgType.Duel; }
    public Item item;
    public int targetX;
    public int targetY;
}
public class MsgTalk : MsgBase//决斗时的聊天
{
    public MsgTalk() { protoName = "MsgTalk"; type = MsgType.Chat; }
    public string message;
}
public class MsgCompro : MsgBase//投降或求和
{
    public MsgCompro() { protoName = "MsgCompro"; type = MsgType.Duel; }
    public ulong targetID = My.oppID;
    public bool tie = true;//是否求和
    public bool answer = false;//该协议是否用来回应对方的求和
}
public class MsgRetry : MsgBase//重新请求接收失败的决斗msg
{
    public MsgRetry() { protoName = "MsgRetry";type = MsgType.System; }
    public int ind = DuelManager.recMsgInd;
}
public class MsgRecon : MsgBase//断线重连时的Msg
{
    public MsgRecon() { protoName = "MsgRecon"; type = MsgType.System; }
    public string mark="A";//A代表断线方，B代表等待方
}


