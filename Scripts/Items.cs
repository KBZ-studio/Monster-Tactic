using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PotionS : ItemBase
{
    public PotionS()
    {
        name = "小药水";
        Item = Item.PotionS;
        hpBonus = 1;
        price = 4;
        isEquip = false;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        foreach (var cm in DuelManager.MyCamps)
        {
            if (cm.monsterData.health > hpBonus)
            { opt.value = hpBonus * 3; break; }
        }
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int recov = target.MaxHP - target.Health;
        if (recov > hpBonus)
        { recov = hpBonus; }
        opt.value = recov * 3;
        return opt;
    }
}
public class PotionM : ItemBase
{
    public PotionM()
    {
        name = "中药水";
        Item = Item.PotionM;
        hpBonus = 2;
        price = 8;
        isEquip = false;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        foreach (var cm in DuelManager.MyCamps)
        {
            if (cm.monsterData.health > hpBonus)
            { opt.value = hpBonus * 3; break; }
        }
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int recov = target.MaxHP - target.Health;
        if (recov > hpBonus)
        { recov = hpBonus; }
        opt.value = recov * 3;
        return opt;
    }
}
public class PotionL : ItemBase
{
    public PotionL()
    {
        name = "大药水";
        Item = Item.PotionL;
        hpBonus = 5;
        price = 20;
        isEquip = false;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        foreach (var cm in DuelManager.MyCamps)
        {
            if (cm.monsterData.health > hpBonus)
            { opt.value = hpBonus * 3; break; }
        }
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int recov = target.MaxHP - target.Health;
        if (recov > hpBonus)
        { recov = hpBonus; }
        opt.value = recov * 3;
        return opt;
    }
}
public class PotionRe : ItemBase
{
    public PotionRe()
    {
        name = "还童药";
        Item = Item.PotionRe;
        price = 10;
        isEquip = false;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.skills = Tool.DuplicateList(bm.MonsterData.skills);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int maxOSK = 0;//单只CM的最多限定技数量
        foreach (var cm in DuelManager.MyCamps)
        {
            int osk = 0;
            foreach (var sk in cm.monsterData.skills)
            {
                SkillBase skb = GameManager.skillDic[sk];
                if(skb.once)
                {
                    osk++;
                }
            }
            if(osk>maxOSK)
            { maxOSK = osk; }
        }
        opt.value = maxOSK * 4;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int rsk = target.MonsterData.skills.Count - target.skills.Count;
        opt.value = rsk * 3;
        return opt;
    }
}
public class WindScroll : ItemBase
{
    public WindScroll()
    {
        name = "疾风卷轴";
        Item = Item.WindScroll;
        price = 6;
        isEquip = false;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.AddState(State.SpeedUp, 1);
    }
    public override bool CanUse(BattleMonster bm)//装备怪兽的限制
    {
        if (bm.Level <= 0|| !bm.MyMonster)
        { return false; }
        if (isEquip && bm.equip.Item != Item.Null)//只能装备一件
        { return false; }
        if(!bm.CanAddState(State.SpeedUp))
        { return false; }
        return true;
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        opt.value = 5;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        if (!target.CanMove())
            return opt;
        List<MoveOPT> mopts1 = SumAI.FiltTarget(target.RealSpeed, 1, target.posX, target.posY);
        List<BattleMonster> tgs1 = SumAI.MoptsToBms(mopts1);//当前能移动到的位置所能打到的敌人
        List<MoveOPT> mopts1B = SumAI.FiltTarget(target.RealSpeed+1, 1, target.posX, target.posY);
        List<BattleMonster> tgs1B = SumAI.MoptsToBms(mopts1);//加速后能打到的敌人
        if (tgs1.Count == 0 && tgs1B.Count > 0)//如果使用前攻击范围内没有目标，使用后有目标则加分
        {
            opt.value += target.RealAtk * 4;
        }
        return opt;
    }
}
public class Sword : ItemBase
{
    public Sword()
    {
        name = "利剑";
        Item = Item.Sword;
        price = 12;
        isEquip = true;
        atkBonus = 1;
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int maxDMSk = 0;//单只CM的DamaMu技能最大数量
        foreach (var cm in DuelManager.MyCamps)
        {
            int dmsk = 0;
            foreach (var sk in cm.monsterData.skills)
            {
                SkillBase skb = GameManager.skillDic[sk];
                if (skb.type==SkiType.DamaMu)
                { dmsk++; }
            }
            if(dmsk>maxDMSk)
            { maxDMSk = dmsk; }
        }
        opt.value = maxDMSk*5+5;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int dmsk = 0;
        foreach (var sk in target.GetSkills())
        {
            SkillBase skb = GameManager.skillDic[sk];
            if (skb.type == SkiType.DamaMu)
            { dmsk++; }
        }
        int sc = dmsk * 5 + target.RealSpeed*2;
        opt.value = Mathf.Clamp(sc,0,target.Health);
        return opt;
    }
}
public class Boot : ItemBase
{
    public Boot()
    {
        name = "跑鞋";
        Item = Item.Boot;
        price = 13;
        isEquip = true;
        spBonus = 1;
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        opt.value = 5;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        if (!target.CanMove())
            return opt;
        List<MoveOPT> mopts1 = SumAI.FiltTarget(0, 1, target.posX, target.posY);
        List<BattleMonster> tgs1 = SumAI.MoptsToBms(mopts1);//身边的敌人
        List<MoveOPT> mopts2 = SumAI.FiltTarget(0, 2, target.posX, target.posY);
        List<BattleMonster> tgs2 = SumAI.MoptsToBms(mopts2);//身边的敌人
        if (tgs1.Count <= 0)
        {
            opt.value += 5;
            if (tgs2.Count <= 0)
            { opt.value += 5; }
        }
        return opt;
    }
}
public class HeavyArmor : ItemBase
{
    public HeavyArmor()
    {
        name = "重甲";
        Item = Item.HeavyArmor;
        price = 13;
        isEquip = true;
        hpBonus = 3;
        maxHpBonus = 3;
    }
    public override int SpeedForm(BattleMonster bm, int speed)
    {
        return 1;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        foreach (var cm in DuelManager.MyCamps)
        {
            if(cm.monsterData.speed<=1)
            { opt.value = 10; break; }
        }
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        if (target.RealSpeed > 1)
        { opt.value -= target.RealSpeed * 4; }
        opt.value += BMActAI.BmPower(target)+5;
        return opt;
    }
}
public class LightArmor : ItemBase
{
    public LightArmor()
    {
        name = "轻甲";
        Item = Item.LightArmor;
        price = 8;
        isEquip = true;
        hpBonus = 1;
        maxHpBonus = 1;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        opt.value = 5;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        opt.value += BMActAI.BmPower(target);
        return opt;
    }
}
public class CurseBlade : ItemBase
{
    public CurseBlade()
    {
        name = "诅咒之刃";
        Item = Item.CurseBlade;
        price = 15;
        isEquip = true;
        atkBonus = 1;
        spBonus = 1;
    }
    public override List<Skill> SkillsForm(List<Skill> skills)
    {
        return new List<Skill>();
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC=0;
        foreach (var cm in DuelManager.MyCamps)
        {
            int sc = 15 - cm.monsterData.skills.Count * 5;
            if(sc>bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        opt.value = target.Health - target.GetSkills().Count * 4;
        return opt;
    }
}
public class Shield : ItemBase
{
    public Shield()
    {
        name = "盾牌";
        Item = Item.Shield;
        price = 8;
        isEquip = true;
        addSkills.Add(Skill.Defend);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            int sc = 6;
            foreach (var sk in cm.monsterData.skills)
            {
                if(addSkills.Contains(sk))//如果已经有该技能
                { sc -= 10; }
                else//如果有其他技能
                { sc -= 2; }
            }
            if (sc > bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = target.Health;
        if(!target.CanSkill())
        { sc -= 10; }    
        foreach (var sk in target.GetSkills())
        {
            if (addSkills.Contains(sk))//如果已经有该技能
            { sc -= 10; }
            else
            { sc -= 2; }
        }
        opt.value = sc;
        return opt;
    }
}
public class Bow : ItemBase
{
    public Bow()
    {
        name = "弓箭";
        Item = Item.Bow;
        price = 8;
        isEquip = true;
        addSkills.Add(Skill.Shoot);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            int sc = 5+cm.monsterData.atk;
            foreach (var sk in cm.monsterData.skills)
            {
                if (addSkills.Contains(sk))//如果已经有该技能
                { sc -= 10; }
                else//如果有其他技能
                { sc -= 2; }
            }
            if (sc > bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override int FocusForm(BattleMonster bm, int focus)
    {
        int fc = focus;
        if (bm.skills.Contains(Skill.Shoot) && fc <= 2)
        { fc++; }
        return fc;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = target.Health+target.RealFocus*2-4;
        if (!target.CanSkill())
        { sc -= 10; }
        foreach (var sk in target.GetSkills())
        {
            if (addSkills.Contains(sk))//如果已经有该技能
            { sc -= 0; }
            else
            { sc -= 2; }
        }
        opt.value = sc;
        return opt;
    }
}
public class Hammer : ItemBase
{
    public Hammer()
    {
        name = "重锤";
        Item = Item.Hammer;
        price = 9;
        isEquip = true;
        addSkills.Add(Skill.HardHit);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            int sc = 2 + cm.monsterData.atk*2;
            foreach (var sk in cm.monsterData.skills)
            {
                if (addSkills.Contains(sk))//如果已经有该技能
                { sc -= 10; }
                else//如果有其他技能
                { sc -= 2; }
            }
            if (sc > bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = target.Health + target.RealAtk * 2 - 4;
        if (!target.CanSkill())
        { sc -= 10; }
        foreach (var sk in target.GetSkills())
        {
            if (addSkills.Contains(sk))//如果已经有该技能
            { sc -= 10; }
            else
            { sc -= 2; }
        }
        opt.value = sc;
        return opt;
    }
}
public class MagicStaff : ItemBase
{
    public MagicStaff()
    {
        name = "魔法杖";
        Item = Item.MagicStaff;
        price = 12;
        isEquip = true;
        addSkills.Add(Skill.MagicArrow);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            int sc = 8 - cm.monsterData.atk * 3;
            foreach (var sk in cm.monsterData.skills)
            {
                if (addSkills.Contains(sk))//如果已经有该技能
                { sc -= 10; }
                else//如果有其他技能
                { sc -= 2; }
            }
            if (sc > bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = 8 + DuelManager.MyEnergy - target.RealAtk * 3;
        if (!target.CanSkill())
        { sc -= 10; }
        foreach (var sk in target.GetSkills())
        {
            if (addSkills.Contains(sk))//如果已经有该技能
            { sc -= 10; }
            else
            { sc -= 2; }
        }
        foreach (var bm in DuelManager.battleMonsters)//判断周围是否有敌人
        {
            if (bm.MyMonster || bm.Level < 0)
                continue;
            int dist = BMActAI.BmDist(target, bm);
            if (dist<3)
            { sc -= (4 - dist) * bm.RealAtk; }
        }
        opt.value = sc;
        return opt;
    }
}
public class FusionBook : ItemBase
{
    public FusionBook()
    {
        name = "融合秘本";
        Item = Item.FusionBook;
        price = 15;
        isEquip = true;
        addSkills.Add(Skill.Fusion);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        opt.value = -1;
        return opt;
    }
}
public class PureAmulet : ItemBase
{
    public PureAmulet()
    {
        name = "纯净护符";
        Item = Item.PureAmulet;
        price = 12;
        isEquip = true;
    }
    public override State stateEffect(BattleMonster bm, State state)
    {
        return State.Null;
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int sc = 0;
        foreach (var cm in DuelManager.OppCamps)//敌方cm能否使用DeBuff技能
        {
            foreach (var sk in cm.monsterData.skills)
            {
                SkillBase skb = GameManager.skillDic[sk];
                if (skb.type == SkiType.DeBuff)
                { sc += 3; }
            }
        }
        opt.value = sc;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = target.Health + BMActAI.BmPower(target)-5;
        sc -= target.CalculState() * 3;
        opt.value = sc;
        return opt;
    }
}
public class FirmSword : ItemBase
{
    public FirmSword()
    {
        name = "不屈之刃";
        Item = Item.FirmSword;
        price = 15;
        isEquip = true;
        hbCostBonus = -1;
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.HitBaCount = 1;
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int maxSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            MonsterData md = cm.monsterData;
            int sc = 0;
            if (md.atk > 0)
            { sc = md.health + md.atk * 3 - 5; }
            if (sc > maxSC)
            { maxSC = sc; }
        }
        opt.value = maxSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = 0;
        if(target.RealAtk>0)
        { sc= target.RealAtk * 4; }
        if(target.HitBaCount<1)
        { sc += target.RealAtk * 2; }
        opt.value = Mathf.Clamp(sc, 0, target.Health);
        return opt;
    }
}
public class SuckDagger : ItemBase
{
    public SuckDagger()
    {
        name = "吸血匕首";
        Item = Item.SuckDagger;
        price = 10;
        isEquip = true;
    }
    public override void killEffect(BattleMonster bm, BattleMonster target)
    {
        bm.SetHP(null, 1);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int maxSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            MonsterData md = cm.monsterData;
            int sc = 0;
            if (md.atk > 0)
            { sc = md.health + md.atk * 2 - 3; }
            if (sc > maxSC)
            { maxSC = sc; }
        }
        opt.value = maxSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = 0;
        if (target.RealAtk > 0)
        { sc = target.Health + target.RealAtk * 2; }
        opt.value = Mathf.Clamp(sc, 0, target.maxHealth);
        return opt;
    }
}
public class GhoulBlade : ItemBase
{
    public GhoulBlade()
    {
        name = "食尸魔剑";
        Item = Item.GhoulBlade;
        price = 15;
        isEquip = true;
    }
    public override void killEffect(BattleMonster bm, BattleMonster target)
    {
        bm.RealAtk += 1;
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int maxSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            MonsterData md = cm.monsterData;
            int sc = 0;
            sc = md.atk*2;
            foreach (var sk in md.skills)
            {
                SkillBase skb = GameManager.skillDic[sk];
                if(skb.type==SkiType.DamaMu|| skb.type == SkiType.DamaRed || skb.type == SkiType.DamaSt)
                { sc += 2; }
                else if(skb.type == SkiType.DamaDe)
                { sc += 3; }
            }
            sc= Mathf.Clamp(sc, 0, md.health);
            if (sc > maxSC)
            { maxSC = sc; }
        }
        opt.value = maxSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = 0;
        sc = target.atk * 2;
        foreach (var sk in target.skills)
        {
            SkillBase skb = GameManager.skillDic[sk];
            if (skb.type == SkiType.DamaMu || skb.type == SkiType.DamaRed || skb.type == SkiType.DamaSt)
            { sc += 2; }
            else if (skb.type == SkiType.DamaDe)
            { sc += 3; }
        }
        opt.value = Mathf.Clamp(sc, 0, target.Health);
        return opt;
    }
}
public class EnegyGear : ItemBase
{
    public EnegyGear()
    {
        name = "能量提取器";
        Item = Item.EnegyGear;
        price = 15;
        isEquip = true;
    }
    public override void killEffect(BattleMonster bm, BattleMonster target)
    {
        if (bm.MyMonster)
        {
            DuelManager.MyEnergy += 1;
        }
        else
        {
            DuelManager.OppEnergy += 1;
        }
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int maxSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            MonsterData md = cm.monsterData;
            int sc = 0;
            sc = md.atk * 2;
            foreach (var sk in md.skills)
            {
                SkillBase skb = GameManager.skillDic[sk];
                if (skb.type == SkiType.DamaMu || skb.type == SkiType.DamaRed || skb.type == SkiType.DamaSt)
                { sc += 2; }
                else if (skb.type == SkiType.DamaDe)
                { sc += 3; }
            }
            sc = Mathf.Clamp(sc, 0, md.health);
            if (sc > maxSC)
            { maxSC = sc; }
        }
        opt.value = maxSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = 0;
        sc = target.atk * 2;
        foreach (var sk in target.skills)
        {
            SkillBase skb = GameManager.skillDic[sk];
            if (skb.type == SkiType.DamaMu || skb.type == SkiType.DamaRed || skb.type == SkiType.DamaSt)
            { sc += 2; }
            else if (skb.type == SkiType.DamaDe)
            { sc += 3; }
        }
        opt.value = Mathf.Clamp(sc, 0, target.Health);
        return opt;
    }
}
public class NecroStaff : ItemBase
{
    Skill newSki = Skill.EvocateI;
    public NecroStaff()
    {
        name = "唤灵杖";
        Item = Item.NecroStaff;
        price = 15;
        isEquip = true;
    }
    public override List<Skill> SkillsForm(List<Skill> skills)
    {
        if (!skills.Contains(newSki))//如果原来的技能不包含指定技能，则添加
        {
            List<Skill> sks = Tool.DuplicateList(skills);
            sks.Add(newSki);
            return sks;
        }
        else//如果包含指定技能则不变
        { return skills; }
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        if(bm.skills.Contains(Skill.EvocateI))
        {
            bm.SetHP(null, 4);
        }
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            MonsterData md = cm.monsterData;
            int sc = md.health + md.speed * 2;
            foreach (var sk in cm.monsterData.skills)
            {
                if (addSkills.Contains(sk) && md.health < 5)//如果已经有该技能且生命上限较低
                { sc -= 6 - md.health; }
                else if (sk != newSki)
                { sc -= 2; }
            }
            if (sc > bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = target.Health + target.RealSpeed * 2;
        if (!target.CanSkill())
        { sc -= 10; }
        foreach (var sk in target.GetSkills())
        {
            if (addSkills.Contains(sk))//如果已经有该技能
            {
                int recv = Mathf.Clamp(target.maxHealth - target.Health, 0, 4);
                sc = recv*3; 
                break; 
            }
            else
            { sc -= 2; }
        }
        opt.value = sc;
        return opt;
    }
}
public class KingLance : ItemBase
{
    public KingLance()
    {
        name = "帝王枪";
        Item = Item.KingLance;
        price = 40;
        isEquip = true;
        atkBonus = 2;
        spBonus = 1;
        maxHpBonus = 5;
        addSkills.Add(Skill.Stab);
    }
    public override BuyOPT EvaBuyValue()
    {
        BuyOPT opt = new BuyOPT();
        int bestSC = 0;
        foreach (var cm in DuelManager.MyCamps)
        {
            MonsterData md = cm.monsterData;
            int sc = md.health + md.speed + md.atk;
            foreach (var sk in cm.monsterData.skills)
            {
                if (sk == Skill.Regenerate || sk == Skill.Reborn)//具有回血技能
                { sc += 5; }
            }
            if (sc > bestSC)
            { bestSC = sc; }
        }
        opt.value = bestSC;
        return opt;
    }
    public override UseOPT EvaUseValue(BattleMonster target)
    {
        UseOPT opt = new UseOPT();
        int sc = target.Health + target.RealSpeed + target.RealAtk;
        foreach (var sk in target.GetSkills())
        {
            if (sk == Skill.Regenerate || sk == Skill.Reborn)//具有回血技能
            { sc += 5; }
        }
        opt.value = sc;
        return opt;
    }
}

public class TopPotion : ItemBase
{
    public TopPotion()
    {
        name = "顶级血瓶";
        Item = Item.TopPotion;
        isEquip = false;
        type = ItemType.Comb;
        fusElements.Add(Item.PotionM);
        fusElements.Add(Item.PotionRe);
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, bm.MaxHP);
    }
}
public class VitalArmor : ItemBase
{
    public VitalArmor()
    {
        name = "活力轻甲";
        Item = Item.VitalArmor;
        isEquip = true;
        type = ItemType.Comb;
        hpBonus = 1;
        maxHpBonus = 1;
        addSkills.Add(Skill.Regenerate);
        fusElements.Add(Item.LightArmor);
        fusElements.Add(Item.PotionS);
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
}
public class PlateArmor : ItemBase
{
    public PlateArmor()
    {
        name = "板甲";
        Item = Item.PlateArmor;
        isEquip = true;
        type = ItemType.Comb;
        hpBonus = 6;
        maxHpBonus = 6;
        fusElements.Add(Item.HeavyArmor);
        fusElements.Add(Item.Shield);
    }
    public override void ConsumEffect(BattleMonster bm)
    {
        bm.SetHP(null, hpBonus);
    }
}
public class HolySword : ItemBase
{
    public HolySword()
    {
        name = "圣剑";
        Item = Item.HolySword;
        isEquip = true;
        type = ItemType.Comb;
        atkBonus = 1;
        addSkills.Add(Skill.Dispel);
        addSkills.Add(Skill.Secure);
        fusElements.Add(Item.Sword);
        fusElements.Add(Item.PureAmulet);
    }
}
public class HolyShield : ItemBase
{
    public HolyShield()
    {
        name = "圣盾";
        Item = Item.HolyShield;
        isEquip = true;
        type = ItemType.Comb;
        addSkills.Add(Skill.Defend);
        addSkills.Add(Skill.Purify);
        addSkills.Add(Skill.Secure);
        fusElements.Add(Item.Shield);
        fusElements.Add(Item.PureAmulet);
    }
}
public class MagicShield : ItemBase
{
    public MagicShield()
    {
        name = "魔法盾";
        Item = Item.MagicShield;
        isEquip = true;
        type = ItemType.Comb;
        addSkills.Add(Skill.Defend);
        addSkills.Add(Skill.Protect);
        fusElements.Add(Item.Shield);
        fusElements.Add(Item.PotionRe);
    }
}
public class BlessAmulet : ItemBase
{
    public BlessAmulet()
    {
        name = "恩惠护符";
        Item = Item.BlessAmulet;
        isEquip = true;
        type = ItemType.Comb;
        addSkills.Add(Skill.Regenerate);
        addSkills.Add(Skill.Purify);
        fusElements.Add(Item.PotionM);
        fusElements.Add(Item.PureAmulet);
    }
}
public class ThundStaff : ItemBase
{
    public ThundStaff()
    {
        name = "法王权杖";
        Item = Item.ThundStaff;
        isEquip = true;
        type = ItemType.Comb;
        addSkills.Add(Skill.Implosion);
        fusElements.Add(Item.MagicStaff);
        fusElements.Add(Item.PotionRe);
    }
}
public class HeroSword : ItemBase
{
    public HeroSword()
    {
        name = "英雄剑";
        Item = Item.HeroSword;
        isEquip = true;
        type = ItemType.Comb;
        atkBonus = 2;
        spBonus = 1;
        addSkills.Add(Skill.DesHardHit);
        fusElements.Add(Item.FirmSword);
        fusElements.Add(Item.CurseBlade);
    }
}
public class VampBlade : ItemBase
{
    public VampBlade()
    {
        name = "吸血鬼刃";
        Item = Item.VampBlade;
        isEquip = true;
        type = ItemType.Comb;
        atkBonus = 1;
        maxHpBonus = 5;
        addSkills.Add(Skill.Suck);
        fusElements.Add(Item.SuckDagger);
        fusElements.Add(Item.PotionL);
    }
}
public class EnergyBoot : ItemBase
{
    public EnergyBoot()
    {
        name = "蓄能鞋";
        Item = Item.EnergyBoot;
        isEquip = true;
        type = ItemType.Comb;
        fusElements.Add(Item.EnegyGear);
        fusElements.Add(Item.Boot);
    }
    public override void skillEffect(BattleMonster bm, BattleMonster target, Skill skill)
    {
        if (skill != Skill.Move)
            return;
        if (bm.MyMonster)
        {
            DuelManager.MyEnergy += 1;
        }
        else
        {
            DuelManager.OppEnergy += 1;
        }
    }
}
public class DeathBlade : ItemBase
{
    public DeathBlade()
    {
        name = "猛鬼剑";
        Item = Item.DeathBlade;
        isEquip = true;
        type = ItemType.Comb;
        fusElements.Add(Item.GhoulBlade);
        fusElements.Add(Item.NecroStaff);
        addSkills.Add(Skill.EvocateII);
        addSkills.Add(Skill.EvocateIII);
    }
    public override void killEffect(BattleMonster bm, BattleMonster target)
    {
        bm.RealAtk += 1;
    }
}
public class GreatBow : ItemBase
{
    public GreatBow()
    {
        name = "卓越之弩";
        Item = Item.GreatBow;
        isEquip = true;
        type = ItemType.Comb;
        fcBonus = 1;
        addSkills.Add(Skill.Shoot);
        addSkills.Add(Skill.DesShoot);
        fusElements.Add(Item.Bow);
        fusElements.Add(Item.Hammer);
    }
}
public class AresBook : ItemBase
{
    public AresBook()
    {
        name = "战神之书";
        Item = Item.AresBook;
        isEquip = true;
        type = ItemType.Comb;
        addSkills.Add(Skill.SuperHit);
        addSkills.Add(Skill.Barrier);
        addSkills.Add(Skill.Teleport);
        fusElements.Add(Item.FusionBook);
        fusElements.Add(Item.PotionRe);
    }
}