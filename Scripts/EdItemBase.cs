using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EdItemBase
{
    public string name;//名称
    public string Name
    {
        get
        {
            return name.Trans();
        }
    }
    private EdItem edItem;//枚举
    public EdItem EdItem
    {
        get { return edItem; }
        set
        {
            edItem = value;
            GameManager.edItemDic.Add(edItem, this);
        }
    }
    public string descrip;//描述
    public int price = 0;//价格
    public EdItemType type = EdItemType.Consum;
    public int sellCount = 0;
    public int dropRate = 0;//是不是应该加个捡到的概率
    public int hpBonus = 0;
    public int enerBonus = 0;
    public int cashBonus = 0;

    public virtual void ConsumEffect()//一次性效果方法
    {
        
    }
    public virtual bool CanUse()
    {
        return true;
    }
    public void Use()
    {
        VfxSfx();
        if (type == EdItemType.Consum || type == EdItemType.Tool)
        {
            ConsumEffect();
        }
        if (type == EdItemType.Consum)
        {
            BagCell selectCell=null;
            foreach (var cl in Bag.cells)
            {
                if (cl.item == edItem)
                {
                    selectCell = cl;
                    break;
                }
            }
            Bag.bagItemDic[edItem]--;//使用后数量-1
            if (Bag.bagItemDic[edItem]<=0)//如果用完
            {
                Bag.bagItemDic.Remove(edItem);
                Bag.RefBag();
            }
            else
            {
                selectCell?.SetItem(edItem);
            }
        }
    }
    public string Intro()
    {
        string hpS = "";
        string enS = "";
        string chS = "";
        if(hpBonus!=0)
        {
            hpS += "血量".Trans();
            if(hpBonus>0)
            { hpS += "+"; }
            hpS+= hpBonus + ".";
        }
        if(enerBonus!=0)
        {
            enS += "能量".Trans();
            if (enerBonus > 0)
            { enS += "+"; }
            enS += enerBonus + ".";
        }
        if(cashBonus!=0)
        {
            chS += "金币".Trans();
            if (cashBonus > 0)
            { chS += "+"; }
            chS += cashBonus + ".";
        }
        string desKey = string.Format("无尽道具*{0}*描述", GameManager.edItemDic[edItem].name);
        string intro = GameManager.edItemDic[edItem].name + ":" + hpS + enS + chS + desKey.Trans();
        return intro;
    }
    private void VfxSfx()//使用时的特效和音效
    {

    }
}
public enum EdItemType
{
    Consum,//消耗品
    Tool,//使用后不会消失
    Trophies,//放在背包就能生效的奖励物品
    Equip,
}
public enum EdItem//无尽模式道具
{
    Null,
    Bandage,//增加体力
    Battery,//增加能量
    CashPouch,//增加金币
    TearGas,//弱化敌人
    Flashbang,//跳过当前层
    Flare,//打开商店
    //打开快速传送点,还是搞成自动打开吧
    //解锁CG，其实可以直接用通关之后的得分来解锁
}
