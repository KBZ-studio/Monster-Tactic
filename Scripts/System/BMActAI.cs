using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using System.Text;

public class BMActAI : MonoBehaviour
{
    public static int useValue = 0;//判定技能是否能用的临界分数

    public static bool DoAIBuy()
    {
        if (DuelManager.MyStocks.Count >= DuelConfig.maxInventItem)//仓库里没空位
        { return false; }
        if (DuelManager.MyShopItems.Count <= 0 && DuelManager.refreshCount >= 1 && DuelManager.marketQue.Count >= 1 && DuelManager.MyCash >= 1)//商店没货时先刷新
        {
            DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = DuelManager.turnOwnerPos };
            DuelManager.tape.dbTape.Add(db);
            //扣除刷新机会
            DuelManager.refreshCount--;
        }
        bool bought = false;//是否购买过
        BuyOPT finOPT = new BuyOPT();
        foreach (var sell in DuelManager.MyShopItems)
        {
            BuyOPT opt = GameManager.itemDic[sell].EvaBuyValue();
            opt.item = sell;
            if(opt.value>finOPT.value)
            { finOPT = opt; }
        }
        if (finOPT.value > 0 && DuelManager.MyCash >= GameManager.itemDic[finOPT.item].price && DuelManager.buyCount >= 1)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = finOPT.item, pos = DuelManager.turnOwnerPos };
            DuelManager.tape.dbTape.Add(db);
            //购买次数-1
            DuelManager.buyCount--;
            bought = true;
        }
        if (finOPT.value <= 0 || DuelManager.MyShopItems.Count <= 0)//如果所有商品都不好或者买了之后商店里空了且金币>1则刷新
        {
            if (DuelManager.refreshCount >= 1 && DuelManager.marketQue.Count >= 1 && DuelManager.MyCash >= 1)
            {
                DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = DuelManager.turnOwnerPos };
                DuelManager.tape.dbTape.Add(db);
                //扣除刷新机会
                DuelManager.refreshCount--;
            }
        }
        return bought;
    }
    public static bool DoAIUse()
    {
        if (DuelManager.MyStocks.Count <= 0 || DuelManager.useCount < 1)
        { return false; }
        bool used = false;
        UseOPT finOPT = new UseOPT();
        foreach (var stock in DuelManager.MyStocks)
        {
            foreach (var bm in DuelManager.battleMonsters)
            {
                if (!GameManager.itemDic[stock].CanUse(bm))
                    continue;
                UseOPT opt = GameManager.itemDic[stock].EvaUseValue(bm);
                opt.target = bm;
                opt.item = stock;
                if (opt.value > finOPT.value)
                { finOPT = opt; }
            }
        }
        if (finOPT.item == Item.Null)
        { return false; }
        if (finOPT.value > DuelManager.MyHome.Health || finOPT.value > GameManager.itemDic[finOPT.item].price)//基地血量还剩得多时尽量不要草率的使用道具
        {
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = finOPT.item, pos = DuelManager.turnOwnerPos };
            db.coords.Add(new Coord { posX = finOPT.target.posX, posY = finOPT.target.posY });
            DuelManager.tape.dbTape.Add(db);
            //扣除对应机会
            DuelManager.useCount--;
            used = true;
        }
        return used;
    }
    public static bool DoAIHS()//使用基地技能
    {
        bool used = false;
        if (My.MyHomeSki == HomeSkill.Null)
        { return false; }
        if (GameManager.homeSkiDic[My.MyHomeSki].Check())
        {
            GameManager.homeSkiDic[My.MyHomeSki].AddCod();
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = My.MyHomeSki, pos = DuelManager.MyHome.ownerPos };
            db.coords = GameManager.homeSkiDic[My.MyHomeSki].coords;
            DuelManager.tape.dbTape.Add(db);
            DuelManager.instance.RightClick();
            used = true;
        }
        return used;
    }
    public static bool DoAIAct(BattleMonster bm)//判断bm的最高分行为并执行
    {
        if (bm.Health <= 0)//防止血量归0之后调用导致BUG
            return false;
        SkiOPT finOPT = FindBestAct(bm);
        if (finOPT.value > useValue)//如果行为值得一用
        {
            return DoAISki(finOPT);
        }
        return false;//没有执行任何动作
    }
    public static SkiOPT FindBestAct(BattleMonster bm,bool containMove=true)
    {
        DuelManager.instance.RightClick();
        List<Skill> actList = new List<Skill>();
        bool canAttack = true;
        bool canMove = true;
        bool canSkill = true;
        if(!containMove)
        { canMove = false; }
        foreach (var bmSt in bm.bmSts)
        {
            if (GameManager.stateDic[bmSt.State].offAttack)
            {
                canAttack = false;
            }
            if (GameManager.stateDic[bmSt.State].offMove)
            {
                canMove = false;
            }
            if (GameManager.stateDic[bmSt.State].offSkill)
            {
                canSkill = false;
            }
        }
        if (bm.ActCount <= 0)
        {
            canAttack = false;
            canSkill = false;
        }
        if (bm.MoveCount <= 0)
        {
            canMove = false;
        }
        if (canAttack)
        {
            actList.Add(Skill.Attack);
        }
        if (canMove)
        {
            actList.Add(Skill.Move);
        }
        if (canSkill)
        {
            DuelManager.selectMonster = bm;
            foreach (var sk1 in bm.GetSkills())//判断哪些技能可以使用
            {
                if (GameManager.skillDic[sk1].CanUse())
                {
                    actList.Add(sk1);
                }
            }
        }
        List<SkiOPT> opts = new List<SkiOPT>();
        foreach (var sk1 in actList)//找出每个技能的最高分OPT
        {
            DuelManager.selectMonster = bm;
            GameManager.skillDic[sk1].Init();
            SkiOPT opt1;
            if (GameManager.skillDic[sk1].Check())//即时技能,直接评分
            {
                opt1 = GameManager.skillDic[sk1].EvaCodValue(bm, new Coord());
            }
            else//需要选择对象的技能
            {
                List<Coord> cods = new List<Coord>();
                foreach (var bam in DuelManager.battleMonsters)
                {
                    if (bam.interact)
                    {
                        Coord cod = new Coord { posX = bam.posX, posY = bam.posY };
                        cods.Add(cod);
                    }
                }
                foreach (var gr1 in DuelManager.grids)
                {
                    if (gr1.interact)
                    {
                        Coord cod = new Coord { posX = gr1.xInd, posY = gr1.yInd };
                        cods.Add(cod);
                    }
                }
                opt1 = GameManager.skillDic[sk1].CompareCods(bm, cods);
            }
            opt1.sk = sk1;
            opt1.value -= GameManager.skillDic[sk1].cost * 2;//根据消耗的能量来降低优先级
            opts.Add(opt1);
            DuelManager.instance.RightClick();
        }
        SkiOPT finOPT = new SkiOPT();
        foreach (var opt1 in opts)//确定最终选择的OPT1
        {
            if (opt1.value > finOPT.value)
            {
                finOPT = opt1;
            }
        }

        return finOPT;
    }
    public static bool DoAISki(SkiOPT opt)//使用指定的opt技能
    {
        if (opt.sk == Skill.Null)
        { return false; }
        if (opt.bm == null)
        { return false; }
        DuelManager.selectMonster = opt.bm;
        DuelManager.targetCols.Clear();
        DuelManager.targetCollider = null;
        GameManager.skillDic[opt.sk].Init();
        if (!GameManager.skillDic[opt.sk].Check())//如果不是即时技能
        { GameManager.skillDic[opt.sk].TransCod(opt.cod); }
        if (GameManager.skillDic[opt.sk].Check())
        {
            GameManager.skillDic[opt.sk].AddCod();
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = opt.sk, skBmCod = new Coord { posX = opt.bm.posX, posY = opt.bm.posY }, pos = DuelManager.turnOwnerPos };
            db.coords = GameManager.skillDic[opt.sk].coords;
            DuelManager.tape.dbTape.Add(db);
            if (opt.sk == Skill.Move)
            { opt.bm.MoveCount -= 1; }
            else
            { opt.bm.ActCount -= 1; }
        }
        DuelManager.instance.RightClick();
        return true;
    }
    public static int TactSc(BattleMonster bm)//计算战略分
    {
        int sc = 0;
        List<BattleMonster> r1bmsMy = SumAI.MoptsToBms(SumAI.FiltTarget(0, 1, bm.posX, bm.posY, true));//距离为1的我方bm
        List<BattleMonster> r1bmsOp = SumAI.MoptsToBms(SumAI.FiltTarget(0, 1, bm.posX, bm.posY));//距离为1的敌方bm
        List<BattleMonster> r2bmsMy = SumAI.MoptsToBms(SumAI.FiltTarget(0, 2, bm.posX, bm.posY, true));//距离为2的我方怪兽
        List<BattleMonster> r2bmsOp = SumAI.MoptsToBms(SumAI.FiltTarget(0, 2, bm.posX, bm.posY));//距离为2的敌方怪兽
        List<BattleMonster> r3bmsMy = SumAI.MoptsToBms(SumAI.FiltTarget(0, 3, bm.posX, bm.posY, true));
        List<BattleMonster> r3bmsOp = SumAI.MoptsToBms(SumAI.FiltTarget(0, 3, bm.posX, bm.posY));
        foreach (var sk in bm.GetSkills())
        {
            SkillBase skb = GameManager.skillDic[sk];
            if (DuelManager.MyEnergy < skb.cost)
                continue;
            if (skb.type == SkiType.DamaDe || skb.type == SkiType.DamaMu || skb.type == SkiType.DamaSt)
            {
                if (skb.ranType == SkiRange.R1 && r1bmsOp.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R2 && r2bmsOp.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R3 && r3bmsOp.Count > 0)
                { sc += 5; }
            }
            else if (skb.type == SkiType.DeBuff)
            {
                if (skb.ranType == SkiRange.R1 && r1bmsOp.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R2 && r2bmsOp.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R3 && r3bmsOp.Count > 0)
                { sc += 5; }
            }
            else if (skb.type == SkiType.Buff)
            {
                if (skb.ranType == SkiRange.R1 && r1bmsMy.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R2 && r2bmsMy.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R3 && r3bmsMy.Count > 0)
                { sc += 5; }
            }
            else if (skb.type == SkiType.Prof)
            {
                if(skb.Skill==Skill.Dispel)
                {
                    foreach (var myBm in r1bmsMy)
                    {
                        int sv = StateValue(myBm);
                        if (sv<0)
                        {
                            sc -= sv;
                            break;
                        }
                    }
                    foreach (var opBm in r1bmsOp)
                    {
                        int sv = StateValue(opBm);
                        if (sv > 0)
                        {
                            sc += sv;
                            break;
                        }
                    }
                }
                else if (skb.Skill == Skill.Steal && r1bmsOp.Count > 0)
                { sc += 5; }
                else if(skb.ranType == SkiRange.R1 && r1bmsMy.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R2 && r2bmsMy.Count > 0)
                { sc += 5; }
                else if (skb.ranType == SkiRange.R3 && r3bmsMy.Count > 0)
                { sc += 5; }
            }
        }
        foreach (var bm2 in DuelManager.battleMonsters)
        {
            if (bm2 != bm)
            {
                sc += BMbenif(bm, bm2);
            }
        }
        sc /= DuelManager.battleMonsters.Count - 1;
        if (r1bmsOp.Count == 1)//当距离为1只有1个敌人时
        {
            BattleMonster opBm = r1bmsOp[0];
            if (!opBm.CanMove() || opBm.RealSpeed <= bm.RealSpeed)//如果这个敌人跑不掉
            {
                sc += BmTwoCompare1(bm,opBm);
            }
        }
        return sc;
    }
    public static int BMbenif(BattleMonster bm1,BattleMonster bm2)//判断bm1对于bm2的有利分
    {
        int sc = 0;
        int dist = BmDist(bm1, bm2);
        if (bm1.Level <= 0 || bm2.Level <= 0)
        {
            if (bm1.ownerPos != bm2.ownerPos && bm2.Level == -1)//对于敌方基地的有利分
            {
                if (bm1.RealAtk > 0)//若bm1有近战实力
                {
                    sc += (10 - dist) * DuelManager.battleMonsters.Count * bm1.RealAtk;//离敌方基地越近越好
                }
            }
            return sc;
        }
        int bpo = BmTwoCompare1(bm1, bm2);//近身战斗力差
        if (bm1.ownerPos != bm2.ownerPos)//我方怪兽和敌方怪兽
        {
            sc += bpo;
            if (!bm1.CanAttack())
            { sc -= 7; }
            if (!bm2.CanAttack())
            { sc += 7; }
            //如果已经近身则视为我方先手
            if (dist == 1)
            { sc += 3 * bm1.RealAtk; }
            else//如果没有近身则根据速度差及距离来算分
            {
                sc += (bm1.RealSpeed - bm2.RealSpeed) * 2;
                int po1 = 5;
                if (bpo > 0)//若bm1强于bm2,则距离越近越好
                {
                    po1 -= dist;
                }
                else if (bpo < 0)
                {
                    po1 += dist;
                }
                sc += po1;
                //还可根据BM1身上的远程技能及距离来加分
            }
        }
        else//都是我方怪兽
        {
            //是否挡住行进或者技能路线、是否成为肉盾
            BattleMonster bm3 = null;//同一方向上的敌人
            if (bm1.posX == bm2.posX)
            {
                if (bm2.posY > bm1.posY)//上侧
                {
                    for (int i = bm2.posY + 1; i <= bm2.posY + 4; i++)
                    {
                        if (i > 8)
                            break;
                        if (DuelManager.gridAr[bm2.posX, i] == null)
                            break;
                        if (DuelManager.gridAr[bm2.posX, i].existMonster)
                        {
                            bm3 = DuelManager.SearchMonster(bm2.posX, i);
                            break;
                        }
                    }
                }
                else//下侧
                {
                    for (int i = bm2.posY - 1; i >= bm2.posY - 4; i++)
                    {
                        if (i < 0)
                            break;
                        if (DuelManager.gridAr[bm2.posX, i] == null)
                            break;
                        if (DuelManager.gridAr[bm2.posX, i].existMonster)
                        {
                            bm3 = DuelManager.SearchMonster(bm2.posX, i);
                            break;
                        }
                    }
                }
            }
            else if (bm1.posY == bm2.posY)
            {
                if (bm2.posX > bm1.posX)//右侧
                {
                    for (int i = bm2.posX + 1; i <= bm2.posX + 4; i++)
                    {
                        if (i > 8)
                            break;
                        if (DuelManager.gridAr[i, bm2.posY] == null)
                            break;
                        if (DuelManager.gridAr[i, bm2.posY].existMonster)
                        {
                            bm3 = DuelManager.SearchMonster(i, bm2.posY);
                            break;
                        }
                    }
                }
                else//左侧
                {
                    for (int i = bm2.posX - 1; i >= bm2.posX - 4; i++)
                    {
                        if (i < 0)
                            break;
                        if (DuelManager.gridAr[i, bm2.posY] == null)
                            break;
                        if (DuelManager.gridAr[i, bm2.posY].existMonster)
                        {
                            bm3 = DuelManager.SearchMonster(i, bm2.posY);
                            break;
                        }
                    }
                }
            }
            if (bm3 != null && bm1.ownerPos != bm3.ownerPos && bm3.Level > 0)//根据bm123的强弱关系来加分
            {
                int point = BmTwoCompare1(bm1, bm3);
                int p = BmTwoCompare1(bm2, bm3);
                if (point < 0)//bm3强于bm1
                {
                    if (p > 0)
                    { sc += p; }
                }
                else if (point > 0)
                {
                    if (p < 0)
                    { sc += p; }
                }
            }
            int opHomeDist1 = Mathf.Abs(bm1.posX - DuelManager.OppHome.posX);//BM1离敌方基地的横向距离
            int opHomeDist2 = Mathf.Abs(bm2.posX - DuelManager.OppHome.posX);
            if (Mathf.Abs(bm1.posY-bm2.posY)<=1)//当两个我方怪兽在Y轴挨得很近,则强的BM应该离敌方基地更近
            {
                if (opHomeDist2 - opHomeDist1 == 1)//bm1离敌方基地的距离比bm2更近1格
                {
                    sc += bpo;
                }
                else if (opHomeDist1 - opHomeDist2 == 1)//bm2离敌方基地的距离比bm1更近1格
                {
                    sc -= bpo;
                }
                if (bm1.RealSpeed > 0 && bm2.RealSpeed > 0)
                {//如果bm12的速度差与位置前后关系相对应，则加分
                    sc += Mathf.Clamp(opHomeDist1 - opHomeDist2, -Mathf.Abs(bm1.RealSpeed - bm2.RealSpeed), Mathf.Abs(bm1.RealSpeed - bm2.RealSpeed)) * (int)Tool.Sign(bm1.RealSpeed - bm2.RealSpeed) * 2;
                }
            }
        }
        return sc;
    }
    public static int BmDist(BattleMonster bm1, BattleMonster bm2)//BM12间的距离
    {
        return (Mathf.Abs(bm1.posX - bm2.posX) + Mathf.Abs(bm1.posY - bm2.posY));
    }
    public static int BmTwoCompare1(BattleMonster bm1,BattleMonster bm2)//近身战力对比
    {
        int sc = 0;
        sc += (bm1.RealAtk - bm2.RealAtk) * 2;
        sc += bm1.Health - bm2.Health;
        if(!bm1.CanAttack())
        { sc -= bm1.RealAtk*2; }
        if(!bm2.CanAttack())
        { sc += bm2.RealAtk * 2; }
        return sc;
    }
    public static bool BmTwoCanBuff(BattleMonster bm1, BattleMonster bm2)//判断两只怪兽是否可以施加增益BUFF
    {
        //不能靠调用Skill.Init的方式来判断因为会和上层的interact冲突
        bool canBuff = false;
        List<Skill> skis1 = bm1.GetSkills();
        List<Skill> skis2 = bm2.GetSkills();
        if (
                skis1.Contains(Skill.Hasten) ||
                skis1.Contains(Skill.Protect) ||
                skis1.Contains(Skill.Train)||
                skis2.Contains(Skill.Hasten) ||
                skis2.Contains(Skill.Protect) ||
                skis2.Contains(Skill.Train) 
                )//其中一只BM有增益技能
        {
            if((Mathf.Abs(bm1.posX - bm2.posX) + Mathf.Abs(bm1.posY - bm2.posY)) == 1)//两只BM距离为1
            { canBuff = true; }
        }
        return canBuff;
    }
    public static int BmPower(BattleMonster bm)//评价bm的战斗力
    {
        int fc= bm.RealAtk + bm.RealSpeed + bm.GetSkills().Count;
        return fc;
    }
    public static int CalDamage(BattleMonster bm,BattleMonster tg,int origDama)//计算打在怪兽身上的实际伤害
    {
        if (tg.Level == -1 && tg.ContainState(State.Secure))
        { return 0; }
        int dama = origDama;
        if (bm.ContainState(State.Phantom) || tg.ContainState(State.Phantom))
        { dama = 0; }
        else if (tg.ContainState(State.Barrier) && dama > 1)
        { dama = 1; }
        else if (tg.ContainState(State.Armour))
        { dama -= 1; }
        if (dama > tg.Health)//造成的伤害不会超过目标血量
        { dama = tg.Health; }
        return dama;
    }
    public static int CalRecov(BattleMonster bm, BattleMonster tg, int origRec)//计算实际回复量
    {
        int rec = origRec;
        if (rec > tg.MaxHP-tg.Health)
        { rec = tg.MaxHP - tg.Health; }
        return rec;
    }
    public static int StateValue(BattleMonster bm)//判断bm身上的状态的价值
    {
        int value = 0;
        bool ofAtt = false;
        bool ofMove = false;
        bool ofSki = false;
        List<Skill> bmSks = bm.GetSkills();
        foreach (var bmSt in bm.bmSts)
        {
            if (ofAtt = false && GameManager.stateDic[bmSt.State].offAttack)
            {
                ofAtt = true;//防止重复算分
                value -= bm.RealAtk * (int)bmSt.Count;
            }
            if (GameManager.stateDic[bmSt.State].offMove)
            {
                ofMove = true;
                value -= bm.RealSpeed * (int)bmSt.Count;
            }
            if (GameManager.stateDic[bmSt.State].offSkill)
            {
                ofSki = true;
                int ener = 0;
                if (bm.MyMonster)
                { ener = DuelManager.MyEnergy; }
                else
                { ener = DuelManager.OppEnergy; }
                value -= Mathf.Clamp(bmSks.Count, 0, 2) * Mathf.Clamp(ener, 0, 3);
            }
            if (bmSt.State == State.Phantom)
            {
                value += Mathf.Clamp((int)bmSt.Count, 0, 2);
                if (bmSks.Contains(Skill.Kill) || bmSks.Contains(Skill.DeathInform))
                { value += 2; }
                if (bmSks.Contains(Skill.EvocateI) || bmSks.Contains(Skill.EvocateII) || bmSks.Contains(Skill.EvocateIII))
                { value += 2; }
                value -= SumAI.GetSkillCount(false, Skill.Kill);
            }
            if (bmSt.State == State.Barrier)
            {
                value += Mathf.Clamp((int)bmSt.Count, 0, bm.Health);
            }
            if (bmSt.State == State.Armour)
            {
                value += Mathf.Clamp((int)bmSt.Count, 0, bm.Health);
            }
            if (bmSt.State == State.Pure)
            {
                int skNum = 0;
                skNum += SumAI.GetSkillCount(false, Skill.DisSkill);
                skNum += SumAI.GetSkillCount(false, Skill.DisMove);
                skNum += SumAI.GetSkillCount(false, Skill.DisAttack);
                skNum += SumAI.GetSkillCount(false, Skill.Empoison);
                skNum += SumAI.GetSkillCount(false, Skill.Entangle);
                skNum += SumAI.GetSkillCount(false, Skill.ShockSpell);
                value += Mathf.Clamp(skNum, 0, (int)bmSt.Count);
            }
            if (bmSt.State == State.Secure)
            {
                foreach (var b1 in DuelManager.battleMonsters)
                {
                    if (!b1.MyMonster && BmDist(bm, b1) < 3)
                    { value += b1.RealAtk * Mathf.Clamp((int)bmSt.Count, 0, 3); }
                }
            }
            if (bmSt.State == State.SpeedUp || bmSt.State == State.DamageUp)
            {
                value += (int)bmSt.Count;
            }
            if (bmSt.State == State.Toxic)
            {
                value -= Mathf.Clamp((int)bmSt.Count, 0, bm.Health) * 2;
            }
        }
        return value;
    }
}
public class BuyOPT//购买道具的选项
{
    public Item item;
    public int value = -10;
}
public class UseOPT//使用道具的选项
{
    public Item item;
    public int value = -10;
    public BattleMonster target;
}
public class SkiOPT
{
    public BattleMonster bm;
    public int value = -10;
    public Skill sk=Skill.Null;
    public Coord cod;
    public int param1;//特殊情况使用
    public int param2;
}
public enum SkiType//技能分类,用于AI识别
{
    Null,
    DamaSt,//伤害与攻击力无关
    DamaMu,//攻击力越高伤害越高
    DamaRed,//攻击力越低伤害越高
    DamaDe,//即死
    Buff,
    DeBuff,
    Prof,//收益
    Wast,//损害
    Move,
    Sum,
    Sp,//特殊效果
}
public enum SkiRange//技能的作用范围,用于AI识别
{
    Null,
    Self,
    R1,
    R2,
    R3,
    Cha,//可变距离
    Free,//任意位置
    Ful,//全屏
    Zone,//特定范围
}
