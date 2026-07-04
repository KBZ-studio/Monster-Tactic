using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Charge : HomeSkiBase
{
    public Charge()
    {
        HomeSki = HomeSkill.Charge;
        name = "充能";
        cost = 2;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
    }
    public override void Update()
    {
        
    }
    public override bool Check()
    {
        return true;
    }
    public override void SyncEffect1(int pos,List<Coord> coords)
    {
        if (pos == My.pos)//我方使用
        {
            int value = DuelManager.OppEnergy - DuelManager.MyEnergy >= 3 ? 4 : 3;
            DuelManager.MyEnergy += value;
        }
        else//对手使用
        {
            int value = DuelManager.MyEnergy - DuelManager.OppEnergy >= 3 ? 4 : 3;
            DuelManager.OppEnergy += value;
        }
    }
}
public class Impact : HomeSkiBase
{
    public Impact()
    {
        HomeSki = HomeSkill.Impact;
        name = "对攻";
        cost = 2;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
    }
    public override void Update()
    {

    }
    public override bool Check()
    {
        return true;
    }
    public override void SyncEffect1(int pos,List<Coord> coords)
    {
        if (pos == My.pos)//我方使用
        {
            int damage = 4;
            if (DuelManager.OppHome.Health < DuelManager.MyHome.Health)
            { damage = 3; }
            else if (DuelManager.OppHome.Health - DuelManager.MyHome.Health >= 6)
            { damage = 5; }
            DuelManager.OppHome.SetHP(DuelManager.MyHome, -damage);
        }
        else//对手使用
        {
            int damage = 4;
            if (DuelManager.MyHome.Health < DuelManager.OppHome.Health)
            { damage = 3; }
            else if (DuelManager.MyHome.Health - DuelManager.OppHome.Health >= 6)
            { damage = 5; }
            DuelManager.MyHome.SetHP(DuelManager.OppHome, -damage);
        }
    }
}
public class Supply : HomeSkiBase
{
    public Supply()
    {
        HomeSki = HomeSkill.Supply;
        name = "补给";
        cost = 0;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if ((bm.MyMonster && bm.Health >= bm.MaxHP) || bm.Level < 0)
            {
                bm.SetInter(false);
            }
        }
    }
    public override void Update()
    {
        base.Update();
    }
    public override bool Check()
    {
        if (DuelManager.targetCollider == null)
            return false;
        if (DuelManager.targetCollider.tag != DuelManager.monsterTag)
            return false;
        targetMonster = DuelManager.targetCollider.GetComponent<BattleMonster>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetMonster.posX, posY = targetMonster.posY });
    }
    public override void SyncEffect1(int pos,List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { 
                targetMonster = battleMonster;
                break;
            }
        }
        int point = 1;
        if (pos == My.pos)//我方使用
        {
            if (!targetMonster.MyMonster)
            { point = -1; }
            targetMonster.SetHP(DuelManager.MyHome, point);
        }
        else//对手使用
        {
            if (targetMonster.MyMonster)
            { point = -1; }
            targetMonster.SetHP(DuelManager.OppHome, point);
        }
    }
}
public class Broadcast : HomeSkiBase
{
    public Broadcast()
    {
        HomeSki = HomeSkill.Broadcast;
        name = "广播";
        cost = 0;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.CalculState()<=0 || bm.Level < 0)
            {
                bm.SetInter(false);
            }
        }
    }
    public override void Update()
    {
        base.Update();
    }
    public override bool Check()
    {
        if (DuelManager.targetCollider == null)
            return false;
        if (DuelManager.targetCollider.tag != DuelManager.monsterTag)
            return false;
        targetMonster = DuelManager.targetCollider.GetComponent<BattleMonster>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetMonster.posX, posY = targetMonster.posY });
    }
    public override void SyncEffect1(int pos,List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            {
                targetMonster = battleMonster;
                break;
            }
        }
        targetMonster.ClearState();
    }
}
public class Punish : HomeSkiBase
{
    public Punish()
    {
        HomeSki = HomeSkill.Punish;
        name = "制裁";
        cost = 1;
    }
    public override bool CanUse()
    {
        if (!CheckHP(cost))
            return false;
        if (DuelManager.CheckMonCount(true) < 3)
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.MyMonster || (Mathf.Abs(bm.posX - DuelManager.MyHome.posX) + Mathf.Abs(bm.posY - DuelManager.MyHome.posY)) != 1 || bm.Level < 0)
            {
                bm.SetInter(false);
            }
        }
    }
    public override void Update()
    {
        base.Update();
    }
    public override bool Check()
    {
        if (DuelManager.targetCollider == null)
            return false;
        if (DuelManager.targetCollider.tag != DuelManager.monsterTag)
            return false;
        targetMonster = DuelManager.targetCollider.GetComponent<BattleMonster>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetMonster.posX, posY = targetMonster.posY });
    }
    public override void SyncEffect1(int pos,List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            {
                targetMonster = battleMonster;
                break;
            }
        }
        if (pos == My.pos)//我方使用
        {
            targetMonster.SetHP(DuelManager.MyHome, -5);
        }
        else//对手使用
        {
            targetMonster.SetHP(DuelManager.OppHome, -5);
        }
    }
}