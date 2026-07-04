using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NullPassive : PassiveBase
{
    public NullPassive()
    {
        AutoEffect = AutoEffect.Null;
    }
}
public class PEner1 : PassiveBase
{
    public PEner1()
    {
        AutoEffect = AutoEffect.PEner1;
        descrip = "增加1点能量";
        worth = 10;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.MyEnergy += 1; }
        else
        { DuelManager.OppEnergy += 1; }
    }
}
public class PEner2 : PassiveBase
{
    public PEner2()
    {
        AutoEffect = AutoEffect.PEner2;
        descrip = "增加2点能量";
        worth = 20;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.MyEnergy += 2; }
        else
        { DuelManager.OppEnergy += 2; }
    }
}
public class MEner1 : PassiveBase
{
    public MEner1()
    {
        AutoEffect = AutoEffect.MEner1;
        descrip = "减少1点能量";
        worth = -8;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.MyEnergy -= 1; }
        else
        { DuelManager.OppEnergy -= 1; }
    }
}
public class MEner2 : PassiveBase
{
    public MEner2()
    {
        AutoEffect = AutoEffect.MEner2;
        descrip = "减少2点能量";
        worth = -16;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.MyEnergy -= 2; }
        else
        { DuelManager.OppEnergy -= 2; }
    }
}
public class PREner1 : PassiveBase
{
    public PREner1()
    {
        AutoEffect = AutoEffect.PREner1;
        descrip = "给对手增加1点能量";
        worth = -10;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.OppEnergy += 1; }
        else
        { DuelManager.MyEnergy += 1; }
    }
}
public class PREner2 : PassiveBase
{
    public PREner2()
    {
        AutoEffect = AutoEffect.PREner2;
        descrip = "给对手增加2点能量";
        worth = -20;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.OppEnergy += 2; }
        else
        { DuelManager.MyEnergy += 2; }
    }
}
public class MREner1 : PassiveBase
{
    public MREner1()
    {
        AutoEffect = AutoEffect.MREner1;
        descrip = "减少对手1点能量";
        worth = 8;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.OppEnergy -= 1; }
        else
        { DuelManager.MyEnergy -= 1; }
    }
}
public class MREner2 : PassiveBase
{
    public MREner2()
    {
        AutoEffect = AutoEffect.MREner2;
        descrip = "减少对手2点能量";
        worth = 16;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.OppEnergy -= 2; }
        else
        { DuelManager.MyEnergy -= 2; }
    }
}
public class MMyHome1 : PassiveBase
{
    public MMyHome1()
    {
        AutoEffect = AutoEffect.MMyHome1;
        descrip = "减少基地1点生命";
        worth = -10;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.MyHome.SetHP(bm, -1); }
        else
        { DuelManager.OppHome.SetHP(bm, -1); }
    }
}
public class MRivHome1 : PassiveBase
{
    public MRivHome1()
    {
        AutoEffect = AutoEffect.MRivHome1;
        descrip = "减少对方基地1点生命";
        worth = 10;
    }
    public override void Effect(BattleMonster bm)
    {
        if (bm.MyMonster)
        { DuelManager.OppHome.SetHP(bm, -1); }
        else
        { DuelManager.MyHome.SetHP(bm, -1); }
    }
}
