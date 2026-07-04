using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBase
{
    public string name;//名称
    public string Name
    {
        get
        {
            return name.Trans();
        }
    }
    private Item item;//枚举
    public Item Item
    {
        get { return item; }
        set
        {
            item = value;
            GameManager.itemDic.Add(Item, this);
        }
    }
    //public string descrip;//描述
    public int price=0;//价格
    public bool isEquip;//是否是装备
    public ItemType type = ItemType.normal;
    public List<Item> fusElements;//融合素材列表
    public List<Skill> addSkills;//附加技能
    public int atkBonus = 0;//攻击力加成
    public int fcBonus = 0;
    public int spBonus = 0;//速度加成
    public int hpBonus = 0;//血量加成
    public int maxHpBonus = 0;//血量上限加成
    public int hbCostBonus = 0;//反击消耗数值加成

    public ItemBase()
    {
        fusElements = new List<Item>();
        addSkills = new List<Skill>();
    }

    public virtual List<Skill> SkillsForm(List<Skill> skills)//改变技能。这里不能增加限定技
    {
        List<Skill> sks = Tool.DuplicateList(skills);
        foreach (var ski in addSkills)
        {
            if (!skills.Contains(ski))//如果原来的技能不包含指定技能，则添加
            {
                sks.Add(ski);
            }
        }
        return sks;
    }
    public virtual int SpeedForm(BattleMonster bm, int speed)//改变速度，情况复杂时使用
    {
        return speed;
    }
    public virtual int FocusForm(BattleMonster bm, int focus)//改变速度，情况复杂时使用
    {
        return focus;
    }
    public virtual int AtkForm(BattleMonster bm, int atk)//改变攻击力，情况复杂时使用
    {
        return atk;
    }
    public virtual BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        opt.value = Mathf.Clamp(DuelManager.MyHome.Health, 2, 15);
        opt.value += DuelManager.MyCash - GameManager.itemDic[Item].price;//考虑价格离现在的金钱数远不远
        return opt;
    }
    public virtual UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        opt.item = Item;
        opt.target = target;
        return opt;
    }

    public virtual void damEffect(BattleMonster bm, BattleMonster target, int delta,Skill ski=Skill.Null)//造成伤害或回血回调
    {
        //不太适用于更改伤害，因为时间点会和原伤害错开
    }
    public virtual void skillEffect(BattleMonster bm, BattleMonster target, Skill skill)//使用技能回调
    {

    }
    public virtual void setHPEffect(BattleMonster source, BattleMonster bm, int delta)//受伤或回血回调
    {
        
    }
    public virtual State stateEffect(BattleMonster bm, State state)//状态改变回调
    {
        return state;
    }
    public virtual void killEffect(BattleMonster bm, BattleMonster target)//击杀回调
    {

    }
    public virtual void deadEffect(BattleMonster source, BattleMonster bm)//死亡回调
    {

    }
    public virtual void turnEffect(BattleMonster bm)//每回合回调
    {

    }

    public virtual void ConsumEffect(BattleMonster bm)//一次性效果方法
    {
        //如果要给怪兽加限定技可以在这里加
    }

    public virtual bool CanUse(BattleMonster bm)//装备怪兽的限制
    {
        if (bm.Level <= 0)
        { return false; }
        if (!bm.MyMonster)
        { return false; }
        if (isEquip && bm.equip.Item != Item.Null)//只能装备一件
        { return false; }
        return true;
    }
    public void Use(BattleMonster bm)
    {
        if(isEquip)//装备
        {
            bm.equip.Item = Item;
        }
        else//消耗品
        {
            ConsumEffect(bm);
        }
        string str1;
        if (My.ident == Identity.Duelist)
        {
            str1 = bm.MyMonster ? "我方".Trans() : "对方".Trans();
        }
        else
        {
            if (DuelManager.turnOwnerPos == 1)
            { str1 = "玩家1".Trans(); }
            else
            { str1 = "玩家2".Trans(); }
        }
        string log = string.Format("使用道具模板A".Trans(), str1, bm.Name, Name);
        DuelManager.AddLogText(log);
        SoundManager.PlaySE(SoundManager.instance.useSE);
        DuelManager.ItemAnim(Item, 0.7f, bm);
    }
    public string Intro()
    {
        string daS = "";
        string spS = "";
        string hpS = "";
        string maxHPS = "";
        string addSkiS = "";
        if (atkBonus!=0)
        {
            daS +="攻击力".Trans();
            if (atkBonus > 0)
            { daS += "+"; }
            daS += atkBonus+".";
        }
        if (spBonus!=0)
        {
            spS += "速度".Trans();
            if (spBonus > 0)
            { spS += "+"; }
            spS += spBonus + ".";
        }
        if(hpBonus!=0)
        {
            hpS += "生命值".Trans();
            if (hpBonus > 0)
            { hpS += "+"; }
            hpS += hpBonus + ".";
        }
        if(maxHpBonus!=0)
        {
            maxHPS += "生命上限".Trans();
            if (maxHpBonus > 0)
            { maxHPS += "+"; }
            maxHPS += maxHpBonus + ".";
        }
        if(addSkills.Count>0)
        {
            addSkiS += "获得技能".Trans();
            for (int i = 0; i < addSkills.Count; i++)
            {
                addSkiS += string.Format("[{0}]", GameManager.skillDic[addSkills[i]].name.Trans());
                if(i!=addSkills.Count-1)
                { addSkiS += "、"; }
                else
                { addSkiS += "."; }
            }
        }
        string desKey = string.Format("道具*{0}*描述", GameManager.itemDic[Item].name);
        string intro = GameManager.itemDic[Item].Name + ":" +daS+spS+hpS+maxHPS+addSkiS+ desKey.Trans();
        return intro;
    }
}
public enum ItemType
{
    normal,//通过购买获得的道具
    Comb,//合成道具
    Special//特殊条件获得的道具
}
