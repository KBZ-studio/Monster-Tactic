using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SumAI : MonoBehaviour
{
    public static bool DoAISum()
    {
        if (!My.MyAI)
        { return false;  }
        if (DuelManager.CheckMonCount(true) >= DuelConfig.popul)
        {
            return false; 
        }
        if (DuelManager.sumCount < 1)
        {
            return false; 
        }
        //筛选出能召唤的怪兽
        List<CampMonster> cmList = new List<CampMonster>();
        foreach (CampMonster cm in DuelManager.MyCamps)
        {
            if (cm.monsterData.level == 1)
            {
                if (DuelManager.MyHome.Health > DuelConfig.sumHPL1)
                { cmList.Add(cm); }
            }
            else if (cm.monsterData.level == 2)
            {
                if (DuelManager.MyEnergy >= cm.monsterData.sumEner + DuelManager.MyMon2Count)
                { cmList.Add(cm); }
            }
            else if (cm.monsterData.level == 3)
            {
                if (DuelManager.MyEnergy >= cm.monsterData.sumEner && !cm.lockSpr.gameObject.activeInHierarchy)
                { cmList.Add(cm); }
            }
        }
        SumOPT opt = DecideCmOPT(cmList);
        if (opt == null || opt.cm == null || opt.value <= 0)
        { return false; }
        else//根据SumOPT来召唤
        {
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = opt.cm.monsterData.name, pos = DuelManager.turnOwnerPos };
            db.coords.Add(new Coord { posX = opt.posX, posY = opt.posY });
            DuelManager.tape.dbTape.Add(db);
        }
        return true;//成功召唤出怪兽
    }
    public static SumOPT DecideCmOPT(List<CampMonster> cmList)//决定召唤哪只cm
    {
        if (cmList.Count < 1)
        { return null; }
        int opEngaNum = 0;//用于判断场上对手BM近战能力的分
        int opShoNum = 0;
        int opSuppNum = 0;
        int opRearNum = 0;
        int opMoveNum = 0;
        int opDist = 50;//用于判断场上对手BM与我方基地距离
        int myEngaNum = 0;//用于判断场上我方BM近战能力的分
        int myShoNum = 0;
        int mySuppNum = 0;
        int myRearNum = 0;
        int myMoveNum = 0;
        int myDist = 50;//用于判断场上我方BM与对手基地距离
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (!bm.MyMonster && bm.Level > 0)
            {
                foreach (var sk in bm.GetSkills())
                {
                    SkillBase skb = GameManager.skillDic[sk];
                    if (skb.type == SkiType.DamaDe || skb.type == SkiType.DamaMu || skb.type == SkiType.DamaSt)
                    {
                        if (skb.ranType == SkiRange.R1)
                        { opEngaNum += 10; }
                        else if (skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                        { opShoNum += 10; }
                        else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                        { opRearNum += 10; }
                    }
                    if (skb.type == SkiType.Buff || skb.type == SkiType.DeBuff || skb.type == SkiType.Prof)
                    {
                        if (skb.ranType == SkiRange.R1 || skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                        { opSuppNum += 10; }
                        else if (skb.ranType == SkiRange.Self)
                        { opEngaNum += 5; }
                        else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                        { opRearNum += 10; }
                    }
                    if (skb.type == SkiType.Move || skb.type == SkiType.Sum)
                    {
                        if (skb.ranType == SkiRange.R1 || skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                        { opSuppNum += 10; }
                        else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                        { opRearNum += 5; }
                        else if (skb.ranType == SkiRange.Self)
                        { opMoveNum += 6; }
                    }
                }
                opEngaNum += bm.RealAtk * 5 + Mathf.Clamp(bm.Health, 0, bm.RealAtk * 6);
                opMoveNum += bm.RealSpeed * 5;
                opDist -= 10 - BMActAI.BmDist(DuelManager.MyHome, bm);
            }
            else if(bm.MyMonster && bm.Level > 0)
            {
                foreach (var sk in bm.GetSkills())
                {
                    SkillBase skb = GameManager.skillDic[sk];
                    if (skb.type == SkiType.DamaDe || skb.type == SkiType.DamaMu || skb.type == SkiType.DamaSt)
                    {
                        if (skb.ranType == SkiRange.R1)
                        { myEngaNum += 10; }
                        else if (skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                        { myShoNum += 10; }
                        else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                        { myRearNum += 10; }
                    }
                    if (skb.type == SkiType.Buff || skb.type == SkiType.DeBuff || skb.type == SkiType.Prof)
                    {
                        if (skb.ranType == SkiRange.R1 || skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                        { mySuppNum += 10; }
                        else if (skb.ranType == SkiRange.Self)
                        { myEngaNum += 5; }
                        else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                        { myRearNum += 10; }
                    }
                    if (skb.type == SkiType.Move || skb.type == SkiType.Sum)
                    {
                        if (skb.ranType == SkiRange.R1 || skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                        { mySuppNum += 10; }
                        else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                        { myRearNum += 5; }
                        else if (skb.ranType == SkiRange.Self)
                        { myMoveNum += 6; }
                    }
                }
                myEngaNum += bm.RealAtk * 5 + Mathf.Clamp(bm.Health, 0, bm.RealAtk * 6);
                myMoveNum += bm.RealSpeed * 5;
                myDist -= 10 - BMActAI.BmDist(DuelManager.OppHome, bm);
            }
        }
        //遍历cmList里的怪兽，根据各项能力指标评分
        List<SumOPT> optList = new List<SumOPT>();
        foreach (var cm in cmList)
        {
            int engaNum = 0;//用于判断近战能力的分
            int shoNum = 0;//用于判断中距离攻击能力的分
            int suppNum = 0;//用于判断怪兽辅助能力的分
            int rearNum = 0;//用于判断全屏距离行为能力的分
            int moveNum = 0;//用于判断移动能力的分
            MonsterData md = cm.monsterData;
            foreach (var sk in md.skills)
            {
                SkillBase skb = GameManager.skillDic[sk];
                if (skb.type == SkiType.DamaDe || skb.type == SkiType.DamaMu || skb.type == SkiType.DamaSt)
                {
                    if (skb.ranType == SkiRange.R1)
                    { engaNum += 10; }
                    else if (skb.ranType == SkiRange.R2|| skb.ranType == SkiRange.R3)
                    { shoNum += 10; }
                    else if(skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                    { rearNum += 10; }
                }
                if (skb.type == SkiType.Buff || skb.type == SkiType.DeBuff || skb.type == SkiType.Prof)
                {
                    if (skb.ranType == SkiRange.R1|| skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                    { suppNum+= 10; }
                    else if (skb.ranType == SkiRange.Self)
                    { engaNum += 5; }
                    else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                    { rearNum += 10; }
                }
                if (skb.type == SkiType.Move || skb.type == SkiType.Sum)
                {
                    if (skb.ranType == SkiRange.R1 || skb.ranType == SkiRange.R2 || skb.ranType == SkiRange.R3)
                    { suppNum += 10; }
                    else if (skb.ranType == SkiRange.Free || skb.ranType == SkiRange.Ful)
                    { rearNum += 5; }
                    else if (skb.ranType == SkiRange.Self)
                    { moveNum += 6; }
                }
            }
            engaNum += md.atk * 5+Mathf.Clamp(md.health,0,md.atk*6);
            moveNum += md.speed * 5;
            SumOPT sopt = new SumOPT();
            sopt.cm = cm;
            sopt.value += Mathf.Clamp(engaNum - opShoNum - opSuppNum,0,100);//近战能力*一个系数再减去对手场上的辅助能力和远程能力
            if (shoNum > 0)//远程能力减去对手场上全屏能力和移动能力
            { sopt.value += Mathf.Clamp(shoNum - opRearNum - opMoveNum, 0, 100); }
            float fac1 = myEngaNum * 0.1f+myShoNum*0.05f;
            if (suppNum > 0)//辅助能力*我方近战系数和远程能力系数,还需要减去我方已有的辅助能力
            { sopt.value += (int)(suppNum * Mathf.Clamp(fac1, 0, 5)) - mySuppNum * 3; }
            //全屏能力则需要根据技能是否能指定目标来判断，如果是无差别伤害则敌人越多越好，我方BM越少越好。如果可以指定目标，则敌方距离我方基地越远越好
            float fac2 = opShoNum*0.1f+opRearNum*0.1f;
            sopt.value += (int)(moveNum * Mathf.Clamp(fac2, 0, 5));//移动能力*对方远程能力和全屏能力系数
            sopt = DecideValue(sopt);//找出该cm在最优召唤位置的分
            optList.Add(sopt);
        }
        SumOPT decOpt = new SumOPT();
        foreach (var opt in optList)
        {
            if(opt==null)
            {
                NetManager.AddPrint("sOptValue is null");
                continue;
            }
            if(opt.value>decOpt.value)
            { decOpt = opt; }
        }
        return decOpt;
    }
    public static SumOPT DecideValue(SumOPT opt)//计算该cm的最高分召唤选择并返回
    {
        List<SumOPT> opts = new List<SumOPT>();
        foreach (Grid grid in DuelManager.grids)//遍历找出哪些位置可以召唤
        {
            if (grid.xInd == CampMonster.SummonXIndex && !grid.existMonster)
            {
                SumOPT opt1 = new SumOPT();
                opt1.cm = opt.cm;
                opt1.value = opt.value;
                opt1.posX = grid.xInd;
                opt1.posY = grid.yInd;
                opts.Add(opt1);
            }
        }
        if(opts.Count<=0)
        { NetManager.AddPrint("dv opts count 0"); }
        SumOPT bestOpt=null;
        int value = -100;
        foreach (SumOPT opt1 in opts)//遍历所有可能的位置召唤选择然后返回最高分的那个选择
        {
            DecidePosValue(opt1);
            if(opt1.value>value)
            {
                value = opt1.value;
                bestOpt = opt1;
            }
        }
        return bestOpt;
    }
    public static void DecidePosValue(SumOPT opt)//为召唤选择加上位置分
    {
        int value = 1;
        if(DuelManager.CheckMonCount(true)==0)
        { value += 20; }

        MonsterData md = opt.cm.monsterData;
        List<MoveOPT> mopts1 = FiltTarget(0, 1, opt.posX, opt.posY);
        List<BattleMonster> tgs1 = MoptsToBms(mopts1);//距离1的敌人
        List<MoveOPT> mopts2 = FiltTarget(0, 2, opt.posX, opt.posY);
        List<BattleMonster> tgs2 = MoptsToBms(mopts2);//距离2的敌人
        List<MoveOPT> mopts3 = FiltTarget(0, 3, opt.posX, opt.posY);
        List<BattleMonster> tgs3 = MoptsToBms(mopts3);//距离3的敌人
        if (md.atk > 0 && tgs1.Count > 0)//若能直接打到距离1的敌人
        {
            value += md.atk * 3;
        }
        foreach (var sk in md.skills)
        {
            SkillBase skb = GameManager.skillDic[sk];
            if (DuelManager.MyEnergy < skb.cost)
                continue;
            if(skb.type == SkiType.DamaDe || skb.type == SkiType.DamaMu || skb.type == SkiType.DamaSt)//攻击性技能的范围内是否有敌人
            {
                if(skb.ranType==SkiRange.R1)
                {
                    if(tgs1.Count>0)
                    { value += 5; }
                }
                else if (skb.ranType == SkiRange.R2)
                {
                    if(tgs2.Count>0)
                    { value += 5; }
                }
                else if (skb.ranType == SkiRange.R3)
                {
                    if (tgs3.Count > 0)
                    { value += 5; }
                }
            }
        }
        //判断在该位置召唤是否会被邻近敌人秒杀
        int enerDama1 = 0;
        foreach (var tg in tgs3)
        {
            if(tg.CanAttack())
            { enerDama1 += tg.RealAtk; }
        }
        if(enerDama1>=md.health)
        { value -= md.health * 4; }
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posY == opt.posY && bm.MyMonster)//前方挡着自己人
            {
                value -= md.atk * 5;
            }
        }
        opt.value += value;
    }
    public static int GetTargetCount(List<MoveOPT> mos)//计算List<MoveOPT>中包含的目标数
    {
        int tarCount = 0;
        foreach (MoveOPT mo in mos)
        {
            tarCount += mo.targets.Count;
        }
        return tarCount;
    }
    /// <summary>
    ///根据速度和技能范围判断当前位置能移动到的位置以及对应的潜在攻击/技能目标
    /// </summary>
    /// <param name="speed">怪兽速度</param>
    /// <param name="range">技能距离</param>
    /// <param name="posX">怪兽坐标X</param>
    /// <param name="posY">怪兽坐标Y</param>
    /// <param name="lev">目标等级限制，低于lev的怪兽不会被选为目标</param>
    /// <param name="isMy">目标是我方还是敌方怪兽</param>
    /// <param name="through">技能是否能穿透</param>
    /// <param name="skew">技能是否可以打到斜方向的目标</param>
    /// <returns></returns>
    public static List<MoveOPT> FiltTarget(int speed, int range, int posX, int posY, bool isMy=false, bool through = true, bool skew = false, int lev = 0)
    {
        List<MoveOPT> opts = new List<MoveOPT>();
        List<Coord> cods = new List<Coord>();
        cods.Add(new Coord { posX = posX, posY = posY });
        for (int i = posX + 1; i <= posX + speed; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[i, posY] == null)
                break;
            if (DuelManager.gridAr[i, posY].existMonster)
                break;
            cods.Add(new Coord { posX = i, posY = posY });
        }
        for (int i = posX - 1; i >= posX - speed; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[i, posY] == null)
                break;
            if (DuelManager.gridAr[i, posY].existMonster)
                break;
            cods.Add(new Coord { posX = i, posY = posY });
        }
        for (int i = posY + 1; i <= posY + speed; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[posX, i] == null)
                break;
            if (DuelManager.gridAr[posX, i].existMonster)
                break;
            cods.Add(new Coord { posX = posX, posY = i });
        }
        for (int i = posY - 1; i >= posY - speed; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[posX, i] == null)
                break;
            if (DuelManager.gridAr[posX, i].existMonster)
                break;
            cods.Add(new Coord { posX = posX, posY = i });
        }
        
        foreach (Coord cod in cods)
        {
            MoveOPT mo = new MoveOPT();
            mo.cod = cod;
            //判断在各个可移动位置使用技能时能把哪些BM作为对象,可穿时不可穿时，我方对象时敌方对象时，可选择斜方向目标作为对象时,
            if(skew==false)//不能选择斜方向目标
            {
                if (through)//无视遮挡
                {
                    foreach (BattleMonster bm in DuelManager.battleMonsters)
                    {
                        if (bm.posX == posX && bm.posY == posY) //不能选择自己为对象
                            continue;
                        if (bm.MyMonster != isMy)
                            continue;
                        if (bm.Level < lev)
                            continue;
                        if (Mathf.Abs(bm.posX - cod.posX) <= range && bm.posY == cod.posY)//同一行
                        {
                            mo.targets.Add(bm);
                        }
                        else if (Mathf.Abs(bm.posY - cod.posY) <= range && bm.posX == cod.posX)//同一列
                        {
                            mo.targets.Add(bm);
                        }
                    }
                }
                else//被遮挡
                {
                    for (int i = cod.posX + 1; i <= cod.posX + range; i++)
                    {
                        if (i > 8)
                            break;
                        if (DuelManager.gridAr[i, cod.posY] == null)
                            break;
                        if (DuelManager.gridAr[i, cod.posY].existMonster)
                        {
                            BattleMonster bm = DuelManager.SearchMonster(i, cod.posY);
                            if (bm.MyMonster == isMy && bm.Level > lev)
                            { mo.targets.Add(bm); }
                            break;
                        }
                    }
                    for (int i = cod.posX - 1; i >= cod.posX - range; i--)
                    {
                        if (i < 0)
                            break;
                        if (DuelManager.gridAr[i, cod.posY] == null)
                            break;
                        if (DuelManager.gridAr[i, cod.posY].existMonster)
                        {
                            BattleMonster bm = DuelManager.SearchMonster(i, cod.posY);
                            if (bm.MyMonster == isMy && bm.Level > lev)
                            { mo.targets.Add(bm); }
                            break;
                        }
                    }
                    for (int i = cod.posY + 1; i <= cod.posY + range; i++)
                    {
                        if (i > 8)
                            break;
                        if (DuelManager.gridAr[cod.posX, i] == null)
                            break;
                        if (DuelManager.gridAr[cod.posX, i].existMonster)
                        {
                            BattleMonster bm = DuelManager.SearchMonster(cod.posX, i);
                            if (bm.MyMonster == isMy && bm.Level > lev)
                            { mo.targets.Add(bm); }
                            break;
                        }
                    }
                    for (int i = cod.posY - 1; i >= cod.posY - range; i--)
                    {
                        if (i < 0)
                            break;
                        if (DuelManager.gridAr[cod.posX, i] == null)
                            break;
                        if (DuelManager.gridAr[cod.posX, i].existMonster)
                        {
                            BattleMonster bm = DuelManager.SearchMonster(cod.posX, i);
                            if (bm.MyMonster == isMy && bm.Level > lev)
                            { mo.targets.Add(bm); }
                            break;
                        }
                    }
                }
            }
            else//可选斜方向怪兽作为目标，默认无视遮挡
            {
                foreach (BattleMonster bm in DuelManager.battleMonsters)
                {
                    if (bm.posX == posX && bm.posY == posY) //不能选择自己为对象
                        continue;
                    if (bm.MyMonster != isMy)
                        continue;
                    if (bm.Level < lev)
                        continue;
                    if (Mathf.Abs(bm.posX - cod.posX) <= range && Mathf.Abs(bm.posY - cod.posY) <= range)
                    {
                        mo.targets.Add(bm);
                    }
                }
            }
        }
        return opts;
    }
    public static List<BattleMonster> MoptsToBms(List<MoveOPT> mos)//将List<MoveOPT>里的目标BM提取出来
    {
        List<BattleMonster> tgs = new List<BattleMonster>();
        if (mos == null)
            return tgs;
        foreach (var mo in mos)
        {
            if(mo.targets!=null)
            { tgs.AddRange(mo.targets); }
        }
        return tgs;
    }
    //判断敌我方最大攻、速、命、技
    public static int GetMaxDamage(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if(bm.RealAtk>value&&bm.MyMonster==isMy)
            { value = bm.RealAtk; }
        }
        return value;
    }
    public static int GetMaxSpeed(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.RealSpeed > value && bm.MyMonster == isMy)
            { value = bm.RealSpeed; }
        }
        return value;
    }
    public static int GetMaxHP(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.Health > value && bm.MyMonster == isMy)
            { value = bm.Health; }
        }
        return value;
    }
    public static int GetMaxSkill(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.GetSkills().Count > value && bm.MyMonster == isMy)
            { value = bm.GetSkills().Count; }
        }
        return value;
    }
    //判断敌我方平均攻、速、命、技
    public static int GetAvgDamage(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.RealAtk; }
        }
        value = value / DuelManager.CheckMonCount(isMy);
        return value;
    }
    public static int GetAvgSpeed(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.RealSpeed; }
        }
        value = value / DuelManager.CheckMonCount(isMy);
        return value;
    }
    public static int GetAvgHP(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.Health; }
        }
        value = value / DuelManager.CheckMonCount(isMy);
        return value;
    }
    public static int GetAvgSkill(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.GetSkills().Count; }
        }
        value = value / DuelManager.CheckMonCount(isMy);
        return value;
    }
    //判断敌我方最小攻、速、命、技
    public static int GetMinDamage(bool isMy)
    {
        int value = 100;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.RealAtk < value && bm.MyMonster == isMy)
            { value = bm.RealAtk; }
        }
        if(value==100)//如果没有怪兽赋过值
        { value = 0; }
        return value;
    }
    public static int GetMinSpeed(bool isMy)
    {
        int value = 100;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.RealSpeed < value && bm.MyMonster == isMy)
            { value = bm.RealSpeed; }
        }
        if (value == 100)//如果没有怪兽赋过值
        { value = 0; }
        return value;
    }
    public static int GetMinHP(bool isMy)
    {
        int value = 100;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.Health < value && bm.MyMonster == isMy)
            { value = bm.Health; }
        }
        if (value == 100)//如果没有怪兽赋过值
        { value = 0; }
        return value;
    }
    public static int GetMinSkill(bool isMy)
    {
        int value = 100;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.GetSkills().Count < value && bm.MyMonster == isMy)
            { value = bm.GetSkills().Count; }
        }
        if (value == 100)//如果没有怪兽赋过值
        { value = 0; }
        return value;
    }
    //判断敌我方攻、速、命、技总和
    public static int GetAmtDamage(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.RealAtk; }
        }
        return value;
    }
    public static int GetAmtSpeed(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.RealSpeed; }
        }
        return value;
    }
    public static int GetAmtHP(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.Health; }
        }
        return value;
    }
    public static int GetAmtSkill(bool isMy)
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value += bm.GetSkills().Count; }
        }
        return value;
    }
    public static int GetSkillCount(bool isMy, Skill ski)//判断某个技能的敌我方拥有数
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy && bm.GetSkills().Contains(ski))
            { value ++; }
        }
        return value;
    }
    public static int GetMonCount(bool isMy, int lev)//判断敌我方某级怪数量
    {
        int count = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.MyMonster == isMy && bm.MonsterData.level == lev)
                count++;
        }
        return count;
    }
    public static int GetMonDiff()//敌方怪兽数减我方怪兽数
    {
        int count = DuelManager.CheckMonCount(false)- DuelManager.CheckMonCount(true);
        return count;
    }
    public static int GetAmtState(bool isMy)//判断敌我方状态数
    {
        int value = 0;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0)
                continue;
            if (bm.MyMonster == isMy)
            { value+=bm.CalculState(); }
        }
        return value;
    }
}
public class SumOPT//召唤选择
{
    public CampMonster cm;
    public int value=0;//分数
    public int posX;//召唤位置
    public int posY;
}
public class MoveOPT//在某位置时，技能可以打到的目标
{
    public Coord cod = new Coord();//移动到的位置
    public List<BattleMonster> targets = new List<BattleMonster>();//位置对应的可选target列表
}
