using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuelBehav//对战时玩家的各种行动
{
    public BehType behType;//行动类型
    public int pos;//采取行动的玩家号
    public List<Coord> coords = new List<Coord>();//技能/物品/召唤的目标
    public string sumCmName;
    public Coord skBmCod;//使用技能的怪兽的坐标
    public Item item;//购买/合成/使用的物品
    public HomeSkill homeSk;//使用的基地技能
    public Skill sk;//使用的技能
    public int duelResult;//决斗结果
}
public class Tape//决斗回放
{
    public List<DuelBehav> dbTape;//回放序列
    public List<Item> shopItems1;//初始商店
    public List<Item> shopItems2;
    public Queue<Item> marketQue;
    public int firstPos;
    public Group group1;
    public Group group2;
    public string asName1;
    public string asName2;
    public HomeSkill homeSki1;
    public HomeSkill homeSki2;
    public int ener;//初始能量
    public int cash;
    public int exHP;
    public float version;
    public string name1;//1号玩家的名称
    public string name2;
}
public enum BehType//行动类型
{
    Sum,
    Sk,
    HomeSk,
    Get,//获得道具
    Use,
    Refresh,
    EndTurn,
    DuelEnd
}
