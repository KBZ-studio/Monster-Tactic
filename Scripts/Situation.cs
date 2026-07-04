using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Situation
{
    public int cash1;
    public int cash2;
    public int energy1;
    public int energy2;
    public int mon2Count1;
    public int mon2Count2;
    public int myPos;
    public Group group1;
    public Group group2;
    public HomeSkill homeSki1 = HomeSkill.Null;
    public HomeSkill homeSki2 = HomeSkill.Null;
    public bool cp3ret1;//我方3级兵是否还在camp
    public bool cp3ret2;
    public bool over = false;//游戏是否已经结束
    public ulong oppID;//对手名字
    public string asName1;
    public string asName2;
    public List<Item> inventItems1;//我方仓库的物品
    public List<Item> inventItems2;
    public List<BMInfo> bmInfos;

    public Situation()
    {
        if (My.ident != Identity.Duelist)//不加这句容易报错
            return;
        if(DuelManager.gameResult<100)
        {
            over = true;
            return;
        }
        over = false;
        cash1 = DuelManager.cash1;
        cash2 = DuelManager.cash2;
        energy1 = DuelManager.energy1;
        energy2 = DuelManager.energy2;
        mon2Count1 = DuelManager.mon2Count1;
        mon2Count2 = DuelManager.mon2Count2;
        myPos = My.pos;
        group1 = My.group1;
        group2 = My.group2;
        homeSki1 = My.homeSki1;
        homeSki2 = My.homeSki2;
        cp3ret1 = false;
        cp3ret2 = false;
        foreach (var cp in DuelManager.camps1)//判断是否还有3级怪
        {
            if (cp.monsterData.level == 3)
            { 
                cp3ret1 = true;
                break;
            }
        }
        foreach (var cp in DuelManager.camps2)
        {
            if (cp.monsterData.level == 3)
            {
                cp3ret2 = true;
                break;
            }
        }
        oppID = My.oppID;
        asName1 = My.asName1;
        asName2 = My.asName2;
        inventItems1 = Tool.DuplicateList(DuelManager.stocks1);
        inventItems2= Tool.DuplicateList(DuelManager.stocks2);
        ExtBMInfos();
    }
    private void ExtBMInfos()//将场上所有棋子信息装入bmInfos
    {
        bmInfos = new List<BMInfo>();
        foreach (var bm in DuelManager.battleMonsters)
        {
            if(bm.Level==-2)//炸弹不一定在集合中，所以另外算
            { continue; }
            BMInfo info = new BMInfo();
            info.posX = bm.posX;
            info.posY = bm.posY;
            info.ownerPos = bm.ownerPos;
            info.level = bm.Level;
            info.name = bm.Name;
            info.health = bm.Health;
            info.maxHealth = bm.maxHealth;
            if (bm.Level>0)
            {
                info.damage = bm.atk;
                info.speed = bm.speed;
                info.hitBaCount = bm.HitBaCount;
                info.hbCost = bm.hbCost;
                info.skills = Tool.DuplicateList(bm.skills);
                for (int i = 0; i <= bm.bmSts.Length - 1; i++)
                {
                    if (bm.bmSts[i].State != State.Null)
                    {
                        info.sts[i] = bm.bmSts[i].State;
                        info.stCounts[i]= bm.bmSts[i].Count;
                    }
                    else
                    {
                        info.sts[i] = State.Null;
                        info.stCounts[i] = 0;
                    }
                }
                info.equip = bm.equip.Item;
            }
            else if(bm.Level == -1)
            {
                for (int i = 0; i <= bm.bmSts.Length - 1; i++)
                {
                    if (bm.bmSts[i].State != State.Null)
                    {
                        info.sts[i] = bm.bmSts[i].State;
                        info.stCounts[i] = bm.bmSts[i].Count;
                    }
                    else
                    {
                        info.sts[i] = State.Null;
                        info.stCounts[i] = 0;
                    }
                }
            }
            bmInfos.Add(info);
        }
        BMInfo info1 = new BMInfo();
        info1.posX = DuelManager.bomb.posX;
        info1.posY = DuelManager.bomb.posY;
        info1.level = DuelManager.bomb.Level;
        info1.health = DuelManager.bomb.Health;
        info1.sleeping = DuelManager.bomb.sleeping;
        info1.stCounts[0] = DuelManager.bomb.StateCount;
        bmInfos.Add(info1);
    }
}
