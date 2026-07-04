using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : SkillBase
{
    public Attack()
    {
        Skill = Skill.Attack;
        name = "攻击";
        effectSE = SoundManager.instance.attackSE;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.SetHP(sourceSync, -sourceSync.RealAtk, Skill);
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster sourceMon = GetSource(cds);
        sourceMon.seq = DOTween.Sequence();
        Vector3 origPostion = sourceMon.transform.position;//起点位置
        sourceMon.seq.Append(sourceMon.transform.DOMove(targetMonster.transform.position, 0.2f));//撞击
        sourceMon.seq.Append(sourceMon.transform.DOMove(origPostion, 0.4f));//退回
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2==null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama>0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6*dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Move : SkillBase
{
    public Move()
    {
        Skill = Skill.Move;
        name = "移动";
        effectSE = SoundManager.instance.moveSE;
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
            bm.SetInter(false);
        }
        for (int i = selectMon.posX + 1; i <= selectMon.posX + selectMon.RealSpeed; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                break;
            DuelManager.gridAr[i, selectMon.posY].SetInter(true);
        }
        for (int i = selectMon.posX - 1; i >= selectMon.posX - selectMon.RealSpeed; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                break;
            DuelManager.gridAr[i, selectMon.posY].SetInter(true);
        }
        for (int i = selectMon.posY + 1; i <= selectMon.posY + selectMon.RealSpeed; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                break;
            DuelManager.gridAr[selectMon.posX, i].SetInter(true);
        }
        for (int i = selectMon.posY - 1; i >= selectMon.posY - selectMon.RealSpeed; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                break;
            DuelManager.gridAr[selectMon.posX, i].SetInter(true);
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
        if (DuelManager.targetCollider.tag != DuelManager.grTag)
            return false;
        targetGrid = DuelManager.targetCollider.GetComponent<Grid>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetGrid.xInd, posY = targetGrid.yInd });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster1 in DuelManager.battleMonsters)
        {
            if (battleMonster1.posX == sourceX && battleMonster1.posY == sourceY)
            {
                sourceSync = battleMonster1;
                break;
            }
        }
        DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
        targetGrid = DuelManager.gridAr[coords[0].posX, coords[0].posY];
        targetGrid.existMonster = true;
        sourceSync.posX = targetGrid.xInd;
        sourceSync.posY = targetGrid.yInd;
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster sourceMon = GetSource(cds);
        sourceMon.transform.DOMove(targetGrid.BMGrPos(), 1);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        int x = bm.posX;
        int y = bm.posY;
        bm.posX = cod.posX;//将位置设为cod位置以便判断该位置能用哪些技能
        bm.posY = cod.posY;
        SkiOPT skOPT=BMActAI.FindBestAct(bm, false);//该bm在该位置能施放的最优技能的得分
        int taSc = BMActAI.TactSc(bm);//战略分
        //NetManager.AddPrint(bm.Name + "战略分" +  cod.posX + cod.posY +":"+ bmSc + "技能分" + cod.posX + cod.posY + ":" + skOPT.value);
        //if (skOPT.value > 0)
        //{ NetManager.AddPrint(bm.Name + GameManager.skillDic[skOPT.sk].name); }
        skOPT.value = Mathf.Clamp(skOPT.value, 0, 100);//防止技能分为负时造成无法移动
        //根据技能分和战略分得出最后的分
        SkiOPT codOPT = new SkiOPT();
        codOPT.bm = bm;
        codOPT.cod = cod;
        codOPT.value = skOPT.value + taSc ;
        codOPT.param1 = skOPT.value;
        codOPT.param2 = taSc;
        bm.posX = x;//还原bm的位置
        bm.posY = y;
        return codOPT;
    }
}

public class HardHit : SkillBase
{
    int mult = 2;
    public HardHit()
    {
        Skill = Skill.HardHit;
        name = "重击";
        cost = 2;
        effectSE = SoundManager.instance.hardHitSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.SetHP(sourceSync, -mult * sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.hardHitEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk*mult;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class StrikeWeak : SkillBase
{
    int mult = 2;
    public StrikeWeak()
    {
        Skill = Skill.StrikeWeak;
        name = "攻击弱点";
        cost = 1;
        install = false;
        effectSE = SoundManager.instance.strikeWeakSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.CalculState() <= 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -mult * sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.strikeWeakEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk * mult;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class SuperHit : SkillBase
{
    int mult = 3;
    public SuperHit()
    {
        Skill = Skill.SuperHit;
        name = "超重击";
        cost = 3;
        effectSE = SoundManager.instance.superHitSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -mult * sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.superHitEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk * mult;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Imitate : SkillBase
{
    SpriteRenderer sr;//特效图
    public Imitate()
    {
        Skill = Skill.Imitate;
        name = "模仿攻击";
        cost = 0;
        install = false;
        effectSE = SoundManager.instance.attackSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        int mult = 1;
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -mult * targetMonster.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        sr=Tool.CreatSprite(targetMonster.MonsterData.sprite);
        sr.transform.position = souMon.transform.position;
        Tool.ChangeSprSize(sr, 1.1f, 1.1f);
        sr.color = new Color(255, 255, 255, 0.5f);
        Sequence seq = DOTween.Sequence();
        seq.Append(sr.transform.DOMove(targetMonster.transform.position, 0.2f));//撞击
        seq.Append(sr.transform.DOMove(souMon.transform.position, 0.4f));//退回
        seq.AppendCallback(DestroyEff);
    }
    private void DestroyEff()
    {
        if (sr != null)
        { GameObject.Destroy(sr.gameObject); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm2.RealAtk;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Suck : SkillBase
{
    public Suck()
    {
        Skill = Skill.Suck;
        name = "吸血";
        cost = 2;
        effectSE = SoundManager.instance.suckSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.SetHP(sourceSync, -sourceSync.RealAtk);
        sourceSync.SetHP(sourceSync, sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.suckEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = -90;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        int rec= bm.RealAtk;//实际回复量
        if(rec>bm.maxHealth-bm.Health)
        { rec = bm.maxHealth - bm.Health; }
        int bmVa = BMActAI.BmPower(bm);
        sc = bm2Va * dama + bmVa * rec;
        codOPT.value = sc;
        return codOPT;
    }
}
public class HuntGiant : SkillBase
{
    int value = 4;
    public HuntGiant()
    {
        Skill = Skill.HuntGiant;
        name = "狩猎巨人";
        cost = 1;
        effectSE = SoundManager.instance.huntGiantSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Health < selectMon.Health + 3 || bm.RealAtk < selectMon.RealAtk)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -value);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.huntGiantEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = value;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class CombHit : SkillBase
{
    public CombHit()
    {
        Skill = Skill.CombHit;
        name = "协作攻击";
        cost = 1;
        install = false;
        effectSE = SoundManager.instance.combHitSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.MyMonster && bm.MonsterData.level > 1)
                return false;
        }
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        int value = 0;
        if(pos==My.pos)//我方使用
        {
            foreach (var bm in DuelManager.battleMonsters)
            {
                if (bm.MyMonster && bm.Level == 1)
                    value++;
            }
        }
        else//对手使用
        {
            foreach (var bm in DuelManager.battleMonsters)
            {
                if (!bm.MyMonster && bm.Level == 1)
                    value++;
            }
        }
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -value);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.combHitEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int value = 0;
        foreach (var bm1 in DuelManager.battleMonsters)
        {
            if (bm1.MyMonster && bm1.Level == 1)
                value++;
        }
        int dama = value;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Sacrifice : SkillBase
{
    public Sacrifice()
    {
        Skill = Skill.Sacrifice;
        name = "鱼死网破";
        cost = 1;
        install = false;
        effectSE = SoundManager.instance.attackSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        int mult = 2;
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -mult * sourceSync.Health);
        sourceSync.Dead();
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster sourceMon = GetSource(cds);
        sourceMon.seq = DOTween.Sequence();
        Vector3 origPostion1 = sourceMon.transform.position;//起点位置
        sourceMon.seq.Append(sourceMon.transform.DOMove(targetMonster.transform.position, 0.2f));//撞击
        sourceMon.seq.Append(sourceMon.transform.DOMove(origPostion1, 0.4f));//退回
        targetMonster.seq = DOTween.Sequence();
        Vector3 origPostion2 = targetMonster.transform.position;//起点位置
        targetMonster.seq.Append(targetMonster.transform.DOMove(sourceMon.transform.position, 0.2f));//撞击
        targetMonster.seq.Append(targetMonster.transform.DOMove(origPostion2, 0.4f));//退回
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int value = bm.Health*2;
        int dama = value;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama - BMActAI.BmPower(bm) * bm.Health;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Demolition : SkillBase
{
    int mult = 2;
    public Demolition()
    {
        Skill = Skill.Demolition;
        name = "拆迁";
        cost = 1;
        effectSE = SoundManager.instance.demolitionSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level != -1)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -mult * sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.demolitionEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk * mult;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Judge : SkillBase
{
    public Judge()
    {
        Skill = Skill.Judge;
        name = "审判";
        cost = 0;
        install = false;
        effectSE = SoundManager.instance.judgeSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        int value = 1;
        if (targetMonster.Level == 2)
        { value = 3; }
        else if (targetMonster.Level >= 3)
        { value = 5; }
        if (targetMonster.Health > 10)
        { value += 2; }
        value += targetMonster.CalculState();
        targetMonster.SetHP(sourceSync, -value);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.judgeEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int value = 1;
        if (bm2.Level == 2)
        { value = 3; }
        else if (bm2.Level >= 3)
        { value = 5; }
        if (bm2.Health > 10)
        { value += 2; }
        value += bm2.CalculState();
        int dama = value;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama - BMActAI.BmPower(bm) * bm.Health;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Kill : SkillBase
{
    SpriteRenderer sr;
    public Kill()
    {
        Skill = Skill.Kill;
        name = "即死";
        cost = 4;
        effectSE = SoundManager.instance.killSE;
        type = SkiType.DamaDe;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.sourceMon = selectMon;
        targetMonster.Dead();
    }
    public override void Anim(List<Coord> cds)
    {
        sr = Tool.CreatSprite(GameManager.instance.killSpr);
        sr.transform.position = targetMonster.transform.position;
        Tool.ChangeSprSize(sr, 0.8f, 1.1f);
        sr.color = new Color(255, 255, 255, 0.1f);
        Sequence seq = DOTween.Sequence();
        seq.Append(sr.DOColor(Color.white, 1));
        seq.AppendCallback(DestroyEff);
    }
    private void DestroyEff()
    {
        if (sr != null)
        { GameObject.Destroy(sr.gameObject); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断目标BM的价值
        int bm2Va = 0;
        bm2Va = BMActAI.BmPower(bm2);
        sc = bm2Va * bm2.Health;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DesHardHit : SkillBase
{
    public DesHardHit()
    {
        Skill = Skill.DesHardHit;
        name = "绝望重击";
        cost = 1;
        effectSE = SoundManager.instance.desHardHitSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.CheckMonCount(true) > 1)
            return false;
        if (DuelManager.CheckMonCount(false) < 2)
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.MyMonster || (Mathf.Abs(battleMonster.posX - selectMon.posX) + Mathf.Abs(battleMonster.posY - selectMon.posY)) != 1)
            {
                battleMonster.SetInter(false);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        int mult;
        if (pos == My.pos)//我方使用
        {
            mult = DuelManager.CheckMonCount(false);
        }
        else//对手使用
        {
            mult = DuelManager.CheckMonCount(true);
        }
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -mult * sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.desHardHitEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 90;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int mult = DuelManager.CheckMonCount(false);
        int dama = bm.RealAtk * mult;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Suppress : SkillBase
{
    public Suppress()
    {
        Skill = Skill.Suppress;
        name = "压制";
        cost = 1;
        effectSE = SoundManager.instance.suppressSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.HitBaCount -= targetMonster.HBCost;
        targetMonster.SetHP(sourceSync, -1);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.suppressEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = 1;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        if (bm2.HitBaCount > 0 && bm2.HBCost > 0 && bm2.Health > dama)//扣除反击机会的价值
        {
            sc += bm2.RealAtk * Mathf.Clamp(bm2.Health, 0, 4);
        }
        codOPT.value = sc;
        return codOPT;
    }
}

public class Shoot : SkillBase
{
    public Shoot()
    {
        Skill = Skill.Shoot;
        name = "射击";
        cost = 2;
        effectSE = SoundManager.instance.shootSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R2;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        int range = 2;
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) == range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) == range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        int value = sourceSync.RealFocus;
        targetMonster.SetHP(sourceSync, -value);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.shootEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        Vector2 instPos = targetMonster.transform.position - direc / 2;//修正位置
        DuelManager.PlayFAnim(partic.gameObject, instPos);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealFocus;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        sc += BMActAI.BmDist(bm, bm2);
        sc += bm.MoveCount * bm.RealSpeed;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Snipe : SkillBase
{
    int range = 3;
    public Snipe()
    {
        Skill = Skill.Snipe;
        name = "狙击";
        cost = 2;
        install = false;
        effectSE = SoundManager.instance.snipeSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) == range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) == range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -3);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.snipeEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = 3;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        sc += BMActAI.BmDist(bm, bm2);
        sc += bm.MoveCount * bm.RealSpeed;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DesShoot : SkillBase
{
    GameObject effObj;
    public DesShoot()
    {
        Skill = Skill.DesShoot;
        name = "绝望射击";
        cost = 1;
        effectSE = SoundManager.instance.desShootSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Cha;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.CheckMonCount(true) > 1)
            return false;
        if (DuelManager.CheckMonCount(false) < 2)
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        int range = DuelManager.CheckMonCount(false);
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if ((Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) == 1)//如果相邻
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) <= range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) <= range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        int value = sourceSync.RealFocus;
        targetMonster.SetHP(sourceSync, -value);
    }
    public override void Anim(List<Coord> cds)
    {
        float speed = 10;
        ParticleSystem partic = GameManager.instance.desShootEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        effObj=DuelManager.PlayFAnim(partic.gameObject, souMon.transform.position);
        float distance = Vector2.Distance(souMon.transform.position, targetMonster.transform.position);
        Sequence seq = DOTween.Sequence();
        seq.Append(effObj.transform.DOMove(targetMonster.transform.position, distance / speed).SetEase(Ease.Linear));//撞击
        seq.AppendCallback(DestroyEff);
    }
    private void DestroyEff()
    {
        if (effObj != null)
        { GameObject.Destroy(effObj); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            codOPT.value = -10;
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealFocus;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        sc += BMActAI.BmDist(bm, bm2);
        sc += bm.MoveCount * bm.RealSpeed;
        codOPT.value = sc;
        return codOPT;
    }
}
public class MagicArrow : SkillBase
{
    GameObject effObj;
    public MagicArrow()
    {
        Skill = Skill.MagicArrow;
        name = "任意箭";
        cost = 2;
        effectSE = SoundManager.instance.magicArrowSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Free;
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
            if (bm.MyMonster || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -1, Skill);
    }
    public override void Anim(List<Coord> cds)
    {
        float speed = 10;
        ParticleSystem partic = GameManager.instance.magicArrowEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        effObj = DuelManager.PlayFAnim(partic.gameObject, souMon.transform.position);
        float distance = Vector2.Distance(souMon.transform.position, targetMonster.transform.position);
        Sequence seq = DOTween.Sequence();
        seq.Append(effObj.transform.DOMove(targetMonster.transform.position, distance / speed).SetEase(Ease.Linear));//撞击
        seq.AppendCallback(DestroyEff);
    }
    private void DestroyEff()
    {
        if (effObj != null)
        { GameObject.Destroy(effObj); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            codOPT.value = -10;
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = 1;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class GetArrow : SkillBase
{
    SpriteRenderer sr;
    public GetArrow()
    {
        Skill = Skill.GetArrow;
        name = "远射准备";
        cost = 0;
        effectSE = SoundManager.instance.getArrowSE;
        type = SkiType.Prof;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.GetSkills().Contains(Skill.OMagicArrow))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        sourceSync.skills.Add(Skill.OMagicArrow);
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        sr = Tool.CreatSprite(GameManager.instance.getArrowSpr);
        sr.transform.position = souMon.transform.position;
        Tool.ChangeSprSize(sr, 1.1f, 1.1f);
        Vector3 rotate = new Vector3(0, 0, 360);
        Sequence seq = DOTween.Sequence();
        seq.Append(sr.transform.DOBlendableRotateBy(rotate, 1,RotateMode.FastBeyond360));
        seq.InsertCallback(1,DestroyEff);
    }
    private void DestroyEff()
    {
        if (sr != null)
        { GameObject.Destroy(sr.gameObject); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 15;
        foreach (var bm2 in DuelManager.battleMonsters)
        {
            if (bm2.ownerPos != bm.ownerPos && BMActAI.BmDist(bm, bm2) < 3)//周围有敌人
            { sc -= 5; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Implosion : SkillBase
{
    public Implosion()
    {
        Skill = Skill.Implosion;
        name = "雷鸣爆弹";
        cost = 6;
        effectSE = SoundManager.instance.implosionSE;
        type = SkiType.DamaRed;
        ranType = SkiRange.Free;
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
            if (bm.MyMonster || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        int value = sourceSync.RealFocus*2;
        targetMonster.SetHP(sourceSync, -value, Skill);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.implosionEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            codOPT.value = -10;
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = sourceSync.RealFocus * 2;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DeathInform : SkillBase
{
    public DeathInform()
    {
        Skill = Skill.DeathInform;
        name = "死亡宣告";
        cost = 4;
        install = false;
        effectSE = SoundManager.instance.deathInformSE;
        type = SkiType.DamaDe;
        ranType = SkiRange.Free;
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
            if (bm.MyMonster || bm.Level < 0 || bm.Health >= 4)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.sourceMon = selectMon;
        targetMonster.Dead2();
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.deathInformEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            codOPT.value = -10;
            return codOPT;
        }
        int sc = -1;
        //判断目标BM的价值
        int bm2Va = 0;
        bm2Va = BMActAI.BmPower(bm2);
        sc = bm2Va * bm2.Health;
        codOPT.value = sc;
        return codOPT;
    }
}
public class RuinCity : SkillBase
{
    int value = 8;
    public RuinCity()
    {
        Skill = Skill.RuinCity;
        name = "灭城星";
        cost = 6;
        install = false;
        effectSE = SoundManager.instance.ruinCitySE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Ful;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.Health < DuelManager.selectMonster.MaxHP)
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        if (pos == My.pos)//我方使用
        {
            DuelManager.OppHome.SetHP(selectMon, -value, Skill);
        }
        else//对手使用
        {
            DuelManager.MyHome.SetHP(sourceSync, -value, Skill);
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds == null)
        { DuelManager.PlayFAnim(GameManager.instance.ruinCityEff.gameObject, DuelManager.OppHome.transform.position); }
        else
        { DuelManager.PlayFAnim(GameManager.instance.ruinCityEff.gameObject, DuelManager.MyHome.transform.position); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = -1;
        if (DuelManager.OppHome.ContainState(State.Secure))
        { sc = -10; }
        else if (DuelManager.OppHome.Health > value)
        { sc = 40; }
        else//能够直接摧毁敌方城堡
        { sc = 100; }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Cannon : SkillBase
{
    bool canDo;//用于check执行要素
    public Cannon()
    {
        Skill = Skill.Cannon;
        name = "火炎炮弹";
        cost = 4;
        useArrow = false;
        effectSE = SoundManager.instance.cannonSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Zone;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        canDo = false;
    }
    public override void Update()
    {
        DuelManager.targetCols.Clear();
        foreach (Grid grid in DuelManager.grids)
        {
            grid.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            bm.SetInter(false);
        }
        //检测光标位置，找到grid或怪兽，使其醒目并添加到Cols
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        int xInd = (int)((mousePos.x - Grid.xStart + Grid.xSpacing / 2) / Grid.xSpacing);
        int yInd = (int)((mousePos.y - Grid.yStart + Grid.ySpacing / 2) / Grid.ySpacing);
        if (xInd < 0 || xInd + 1 > 8 || yInd < 0 || yInd + 1 > 8)//除了确保光标所在格子不超出索引，还要确保相邻格子不超出索引
            return;
        List<Grid> grids = new List<Grid>();
        grids.Add(DuelManager.gridAr[xInd, yInd]);
        grids.Add(DuelManager.gridAr[xInd + 1, yInd]);
        grids.Add(DuelManager.gridAr[xInd, yInd + 1]);
        grids.Add(DuelManager.gridAr[xInd + 1, yInd + 1]);
        foreach (var gd in grids)
        {
            if (gd == null)
                return;
        }
        foreach (var gd in grids)
        {
            if (gd.existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(gd.xInd, gd.yInd);
                if (monster == null)//休眠炸弹找不到引用
                    continue;
                if (monster == selectMon)//不能在自己身边释放
                {
                    canDo = false;
                    return;
                }
                if (monster.Level > 0)
                { monster.SetInter(true); }
                DuelManager.targetCols.Add(monster.Coll());
            }
            else
            {
                gd.SetInter(true);
                DuelManager.targetCols.Add(gd.Coll());
            }
        }
        canDo = true;
    }
    public override bool Check()
    {
        if (Input.GetMouseButtonDown(0))
            return DuelManager.targetCols.Count > 0 && canDo;
        else
            return false;
    }
    public override void AddCod()
    {
        for (int i = DuelManager.targetCols.Count - 1; i >= 0; i--)
        {
            Collider2D collider = DuelManager.targetCols[i];
            if (collider.tag == DuelManager.monsterTag)
            {
                BattleMonster monster = collider.GetComponent<BattleMonster>();
                coords.Add(new Coord { posX = monster.posX, posY = monster.posY });
            }
            else//如果为格子
            {
                Grid grid = collider.GetComponent<Grid>();
                coords.Add(new Coord { posX = grid.xInd, posY = grid.yInd });
            }
        }
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        int value = sourceSync.RealFocus;
        for (int i = coords.Count - 1; i >= 0; i--)
        {
            Coord coord = coords[i];
            if (DuelManager.gridAr[coord.posX, coord.posY].existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(coord.posX, coord.posY);
                if (monster.Level > 0)
                { monster.SetHP(sourceSync, -value); }
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds != null)
        {
            coords = cds;
        }
        float xSum = 0;
        float ySum = 0;
        foreach (var cd in coords)
        {
            xSum += DuelManager.gridAr[cd.posX, cd.posY].transform.position.x;
            ySum += DuelManager.gridAr[cd.posX, cd.posY].transform.position.y;
        }
        float x = xSum / 4;
        float y = ySum / 4;
        Vector2 pos = new Vector2(x, y);//在4个目标的中间出现特效
        DuelManager.PlayFAnim(GameManager.instance.cannonEff.gameObject, pos);
    }
    public override bool TransCod(Coord cod)
    {
        if (cod.posX < 0 || cod.posX + 1 > 8 || cod.posY < 0 || cod.posY + 1 > 8)//除了确保光标所在格子不超出索引，还要确保相邻格子不超出索引
            return false;
        List<Grid> grids = new List<Grid>();
        grids.Add(DuelManager.gridAr[cod.posX, cod.posY]);
        grids.Add(DuelManager.gridAr[cod.posX + 1, cod.posY]);
        grids.Add(DuelManager.gridAr[cod.posX, cod.posY + 1]);
        grids.Add(DuelManager.gridAr[cod.posX + 1, cod.posY + 1]);
        foreach (var gd in grids)
        {
            if (gd == null)
                return false;
        }
        foreach (var gd in grids)
        {
            if (gd.existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(gd.xInd, gd.yInd);
                if (monster == null)//休眠炸弹找不到引用
                    continue;
                if (monster == selectMon)//不能在自己身边释放
                {
                    canDo = false;
                    return false;
                }
                DuelManager.targetCols.Add(monster.Coll());
            }
            else
            {
                DuelManager.targetCols.Add(gd.Coll());
            }
        }
        canDo = true;
        return true;
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        if (cod.posX < 0 || cod.posX + 1 > 8 || cod.posY < 0 || cod.posY + 1 > 8)//除了确保光标所在格子不超出索引，还要确保相邻格子不超出索引
        { return codOPT; }
        List<Grid> grids = new List<Grid>();
        grids.Add(DuelManager.gridAr[cod.posX, cod.posY]);
        grids.Add(DuelManager.gridAr[cod.posX + 1, cod.posY]);
        grids.Add(DuelManager.gridAr[cod.posX, cod.posY + 1]);
        grids.Add(DuelManager.gridAr[cod.posX + 1, cod.posY + 1]);
        foreach (var gd in grids)
        {
            if (gd == null)
                return codOPT;
        }
        List<BattleMonster> tgs = new List<BattleMonster>();
        foreach (var gd in grids)
        {
            if (gd.existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(gd.xInd, gd.yInd);
                if (monster == null)//休眠炸弹找不到引用
                    continue;
                if (monster == bm)//不能在自己身边释放
                {
                    return codOPT;
                }
                tgs.Add(monster);
            }
        }
        int sc = 0;
        int value = bm.RealFocus;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm,tg,value);
            if(tg.MyMonster)//打到自己人
            { sc -= BMActAI.BmPower(tg) * dama; }
            else
            { sc += BMActAI.BmPower(tg) * dama; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class MassDistortion : SkillBase
{
    public MassDistortion()
    {
        Skill = Skill.MassDistortion;
        name = "重力反噬";
        cost = 3;
        install = false;
        effectSE = SoundManager.instance.massDistortionSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.R2;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        int range = 2;
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (bm.Health <= 1 || bm.Level < 0)
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) <= range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) <= range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        int value = Mathf.CeilToInt((float)targetMonster.Health / 2);
        targetMonster.SetHPTo(sourceSync, value);
    }
    public override void Anim(List<Coord> cds)
    {
        targetMonster.transform.DOPunchScale(new Vector2(0.5f, 0.5f), 0.8f);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            codOPT.value = -10;
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = targetMonster.Health-Mathf.CeilToInt((float)targetMonster.Health / 2);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        sc += BMActAI.BmDist(bm, bm2);
        sc += bm.MoveCount * bm.RealSpeed;
        codOPT.value = sc;
        return codOPT;
    }
}
public class FireRain : SkillBase
{
    public FireRain()
    {
        Skill = Skill.FireRain;
        name = "火雨";
        cost = 1;
        install = false;
        effectSE = SoundManager.instance.fireRainSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Ful;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        int value = sourceSync.RealFocus-1;
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm = DuelManager.battleMonsters[i];
            if (bm.Level > 0)
            { bm.SetHP(selectMon, -value); }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.fireRainEff.gameObject, Vector2.zero);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        foreach (var tg in DuelManager.battleMonsters)
        {
            if (tg.Level < 0)
                continue;
            int dam = bm.RealFocus - 1;
            int dama = BMActAI.CalDamage(bm, tg, dam);
            if (tg.MyMonster)//打到自己人
            { sc -= BMActAI.BmPower(tg) * dama; }
            else
            { sc += BMActAI.BmPower(tg) * dama; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Armageddon : SkillBase
{
    public Armageddon()
    {
        Skill = Skill.Armageddon;
        name = "世界末日";
        cost = 4;
        effectSE = SoundManager.instance.armageddonSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Ful;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        BattleMonster.SetHPMulti(DuelManager.battleMonsters, sourceSync, -4);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.armageddonEff.gameObject, Vector2.zero);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        foreach (var tg in DuelManager.battleMonsters)
        {
            int dama = BMActAI.CalDamage(bm, tg, 4);
            if (tg.Level > 0)
            {
                if (tg.MyMonster)//打到自己人
                { sc -= BMActAI.BmPower(tg) * dama; }
                else
                { sc += BMActAI.BmPower(tg) * dama; }
            }
            else if (tg.Level == -1)
            {
                if (tg.MyMonster)//我方基地
                { 
                    sc -= 6 * dama;
                    if (tg.Health <= dama)
                    { sc -= 100; }
                }
                else//敌方基地
                {
                    sc += 6 * dama; 
                    if(tg.Health<=dama)
                    { sc += 100; }
                }
            }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class DoomShine : SkillBase
{
    public DoomShine()
    {
        Skill = Skill.DoomShine;
        name = "毁灭之光";
        cost = 4;
        install = false;
        effectSE = SoundManager.instance.doomShineSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Ful;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        int value = sourceSync.RealFocus;
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm = DuelManager.battleMonsters[i];
            if (bm.Level > 0 && bm != sourceSync)
            { bm.SetHP(selectMon, -value); }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.doomShineEff.gameObject, Vector2.zero);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        foreach (var tg in DuelManager.battleMonsters)
        {
            if (tg.Level < 0 || tg == bm)
                continue;
            int dam = bm.RealFocus;
            int dama = BMActAI.CalDamage(bm, tg, dam);
            if (tg.MyMonster)//打到自己人
            { sc -= BMActAI.BmPower(tg) * dama; }
            else
            { sc += BMActAI.BmPower(tg) * dama; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}

public class DashAttack : SkillBase
{
    public DashAttack()
    {
        Skill = Skill.DashAttack;
        name = "突进攻击";
        cost = 2;
        effectSE = SoundManager.instance.dashAttackSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Cha;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        for (int i = selectMon.posX + 1; i <= selectMon.posX + selectMon.RealSpeed + 1; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(i, selectMon.posY);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posX) > 1)//如果最近的棋子不是我方怪兽，且距离在2以上
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posX - 1; i >= selectMon.posX - selectMon.RealSpeed - 1; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(i, selectMon.posY);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posX) > 1)
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posY + 1; i <= selectMon.posY + selectMon.RealSpeed + 1; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, i);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posY) > 1)
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posY - 1; i >= selectMon.posY - selectMon.RealSpeed - 1; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, i);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posY) > 1)
                {
                    bm.SetInter(true);
                }
                break;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, -sourceSync.RealAtk);
        if (sourceSync.posX == targetMonster.posX)
        {
            if (sourceSync.posY - targetMonster.posY > 0)//我方怪在下
            {
                DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY + 1].existMonster = true;
                sourceSync.posY = targetMonster.posY + 1;
            }
            else//我方怪在上
            {
                DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY - 1].existMonster = true;
                sourceSync.posY = targetMonster.posY - 1;
            }
        }
        else if (sourceSync.posY == targetMonster.posY)
        {
            if (sourceSync.posX - targetMonster.posX > 0)//我方怪在右
            {
                DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX + 1, targetMonster.posY].existMonster = true;
                sourceSync.posX = targetMonster.posX + 1;
            }
            else//我方怪在左
            {
                DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX - 1, targetMonster.posY].existMonster = true;
                sourceSync.posX = targetMonster.posX - 1;
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster sourceMon = GetSource(cds);
        sourceMon.seq = DOTween.Sequence();
        Vector3 endPostion = DuelManager.gridAr[sourceMon.posX,sourceMon.posY].BMGrPos();//最后位置
        sourceMon.seq.Append(sourceMon.transform.DOMove(targetMonster.transform.position, 0.3f).SetEase(Ease.Linear));//撞击
        sourceMon.seq.Append(sourceMon.transform.DOMove(endPostion, 0.3f));//退回
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            codOPT.value = -10;
            return codOPT;
        }
        int sc = -1;
        //判断能对目标BM造成多少伤害
        int dama = bm.RealAtk;
        dama = BMActAI.CalDamage(bm, bm2, dama);
        //判断目标BM的价值
        int bm2Va = 0;
        if (dama > 0)
        {
            bm2Va += BMActAI.BmPower(bm2);
            if (bm2.Level == -1)//基地的价值
            { bm2Va += 6 * dama; }
        }
        sc = bm2Va * dama;
        //以后还要加上移动位置的战略分
        codOPT.value = sc;
        return codOPT;
    }
}
public class LineAttack : SkillBase
{
    int range = 3;
    public LineAttack()
    {
        Skill = Skill.LineAttack;
        name = "一字斩";
        cost = 3;
        useArrow = false;
        effectSE = SoundManager.instance.lineAttackSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Zone;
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
        DuelManager.targetCols.Clear();
        Vector2 direc = Camera.main.ScreenToWorldPoint(Input.mousePosition) - selectMon.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        foreach (Grid grid in DuelManager.grids)
        {
            grid.SetInter(false);
        }
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = selectMon.posY - 1; i >= selectMon.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[selectMon.posX, i].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = selectMon.posX + 1; i <= selectMon.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[i, selectMon.posY].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = selectMon.posY + 1; i <= selectMon.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[selectMon.posX, i].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = selectMon.posX - 1; i >= selectMon.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[i, selectMon.posY].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
    }
    public override bool Check()
    {
        if (Input.GetMouseButtonDown(0))
            return DuelManager.targetCols.Count > 0;
        else
            return false;
    }
    public override void AddCod()
    {
        for (int i = DuelManager.targetCols.Count - 1; i >= 0; i--)
        {
            Collider2D collider = DuelManager.targetCols[i];
            if (collider.tag == DuelManager.monsterTag)
            {
                BattleMonster monster = collider.GetComponent<BattleMonster>();
                coords.Add(new Coord { posX = monster.posX, posY = monster.posY });
            }
            else//如果为格子
            {
                Grid grid = collider.GetComponent<Grid>();
                coords.Add(new Coord { posX = grid.xInd, posY = grid.yInd });
            }
        }
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        for (int i = coords.Count - 1; i >= 0; i--)
        {
            Coord coord = coords[i];
            if (DuelManager.gridAr[coord.posX, coord.posY].existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(coord.posX, coord.posY);
                monster.SetHP(sourceSync, -sourceSync.RealAtk);
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds != null)
        {
            coords = cds;
        }
        float xSum = 0;
        float ySum = 0;
        foreach (var cd in coords)
        {
            xSum += DuelManager.gridAr[cd.posX, cd.posY].transform.position.x;
            ySum += DuelManager.gridAr[cd.posX, cd.posY].transform.position.y;
        }
        float x = xSum / coords.Count;
        float y = ySum / coords.Count;
        Vector2 pos = new Vector2(x, y);
        ParticleSystem partic = GameManager.instance.lineAttackEff;
        ParticleSystem.MainModule pm = partic.main;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = DuelManager.gridAr[coords[0].posX, coords[0].posY].transform.position - souMon.transform.position;
        float angle = Vector2.Angle(Vector2.left, direc);
        Vector3 cross = Vector3.Cross(Vector2.left, direc);
        angle *= -Mathf.Sign(cross.z);
        pm.startRotation = Mathf.PI / 180 * (angle - origRot);
        DuelManager.PlayFAnim(partic.gameObject, pos);
    }
    public override bool TransCod(Coord cod)
    {
        Vector2 direc = DuelManager.gridAr[cod.posX,cod.posY].transform.position - selectMon.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = selectMon.posY - 1; i >= selectMon.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = selectMon.posX + 1; i <= selectMon.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = selectMon.posY + 1; i <= selectMon.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = selectMon.posX - 1; i >= selectMon.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        return true;
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        Vector2 direc = DuelManager.gridAr[cod.posX, cod.posY].transform.position - bm.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = bm.posY - 1; i >= bm.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[bm.posX, i] == null)
                    break;
                if (DuelManager.gridAr[bm.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == bm.posX && monster.posY == i)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = bm.posX + 1; i <= bm.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, bm.posY] == null)
                    break;
                if (DuelManager.gridAr[i, bm.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == bm.posY)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = bm.posY + 1; i <= bm.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[bm.posX, i] == null)
                    break;
                if (DuelManager.gridAr[bm.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == bm.posX && monster.posY == i)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = bm.posX - 1; i >= bm.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, bm.posY] == null)
                    break;
                if (DuelManager.gridAr[i, bm.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == bm.posY)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.RealAtk);
            if (tg.Level > 0)
            {
                if (tg.MyMonster)//打到自己人
                { sc -= BMActAI.BmPower(tg) * dama; }
                else
                { sc += BMActAI.BmPower(tg) * dama; }
            }
            else if (tg.Level == -1)
            {
                if (tg.MyMonster)//我方基地
                {
                    sc -= 6 * dama;
                    if (tg.Health <= dama)
                    { sc -= 100; }
                }
                else//敌方基地
                {
                    sc += 6 * dama;
                    if (tg.Health <= dama)
                    { sc += 100; }
                }
            }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Stab : SkillBase
{
    int range = 2;
    public Stab()
    {
        Skill = Skill.Stab;
        name = "穿刺";
        cost = 2;
        useArrow = false;
        effectSE = SoundManager.instance.stabSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Zone;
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
        DuelManager.targetCols.Clear();
        Vector2 direc = Camera.main.ScreenToWorldPoint(Input.mousePosition) - selectMon.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);
        angle *= -Mathf.Sign(cross.z);
        foreach (Grid grid in DuelManager.grids)
        {
            grid.SetInter(false);
        }
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = selectMon.posY - 1; i >= selectMon.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[selectMon.posX, i].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = selectMon.posX + 1; i <= selectMon.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[i, selectMon.posY].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = selectMon.posY + 1; i <= selectMon.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[selectMon.posX, i].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = selectMon.posX - 1; i >= selectMon.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[i, selectMon.posY].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
    }
    public override bool Check()
    {
        if (Input.GetMouseButtonDown(0))
            return DuelManager.targetCols.Count > 0;
        else
            return false;
    }
    public override void AddCod()
    {
        for (int i = DuelManager.targetCols.Count - 1; i >= 0; i--)
        {
            Collider2D collider = DuelManager.targetCols[i];
            if (collider.tag == DuelManager.monsterTag)
            {
                BattleMonster monster = collider.GetComponent<BattleMonster>();
                coords.Add(new Coord { posX = monster.posX, posY = monster.posY });
            }
            else//如果为格子
            {
                Grid grid = collider.GetComponent<Grid>();
                coords.Add(new Coord { posX = grid.xInd, posY = grid.yInd });
            }
        }
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        for (int i = coords.Count - 1; i >= 0; i--)
        {
            Coord coord = coords[i];
            if (DuelManager.gridAr[coord.posX, coord.posY].existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(coord.posX, coord.posY);
                monster.SetHP(sourceSync, -sourceSync.RealAtk);
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds != null)
        {
            coords = cds;
        }
        float xSum = 0;
        float ySum = 0;
        foreach (var cd in coords)
        {
            xSum += DuelManager.gridAr[cd.posX, cd.posY].transform.position.x;
            ySum += DuelManager.gridAr[cd.posX, cd.posY].transform.position.y;
        }
        float x = xSum / coords.Count;
        float y = ySum / coords.Count;
        Vector2 pos = new Vector2(x, y);
        ParticleSystem partic = GameManager.instance.stabEff;
        ParticleSystem.MainModule pm = partic.main;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = DuelManager.gridAr[coords[0].posX, coords[0].posY].transform.position - souMon.transform.position;
        float angle = Vector2.Angle(Vector2.left, direc);
        Vector3 cross = Vector3.Cross(Vector2.left, direc);
        angle *= -Mathf.Sign(cross.z);
        pm.startRotation = Mathf.PI / 180 * (angle - origRot);
        DuelManager.PlayFAnim(partic.gameObject, pos);
    }
    public override bool TransCod(Coord cod)
    {
        Vector2 direc = DuelManager.gridAr[cod.posX, cod.posY].transform.position - selectMon.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = selectMon.posY - 1; i >= selectMon.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = selectMon.posX + 1; i <= selectMon.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = selectMon.posY + 1; i <= selectMon.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = selectMon.posX - 1; i >= selectMon.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        return true;
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        Vector2 direc = DuelManager.gridAr[cod.posX, cod.posY].transform.position - bm.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = bm.posY - 1; i >= bm.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[bm.posX, i] == null)
                    break;
                if (DuelManager.gridAr[bm.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == bm.posX && monster.posY == i)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = bm.posX + 1; i <= bm.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, bm.posY] == null)
                    break;
                if (DuelManager.gridAr[i, bm.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == bm.posY)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = bm.posY + 1; i <= bm.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[bm.posX, i] == null)
                    break;
                if (DuelManager.gridAr[bm.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == bm.posX && monster.posY == i)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = bm.posX - 1; i >= bm.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, bm.posY] == null)
                    break;
                if (DuelManager.gridAr[i, bm.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == bm.posY)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.RealAtk);
            if (tg.Level > 0)
            {
                if (tg.MyMonster)//打到自己人
                { sc -= BMActAI.BmPower(tg) * dama; }
                else
                { sc += BMActAI.BmPower(tg) * dama; }
            }
            else if (tg.Level == -1)
            {
                if (tg.MyMonster)//我方基地
                {
                    sc -= 6 * dama;
                    if (tg.Health <= dama)
                    { sc -= 100; }
                }
                else//敌方基地
                {
                    sc += 6 * dama;
                    if (tg.Health <= dama)
                    { sc += 100; }
                }
            }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class AhrimanLaser : SkillBase
{
    int range = 9;
    public AhrimanLaser()
    {
        Skill = Skill.AhrimanLaser;
        name = "欧利曼轰天炮";
        cost = 0;
        useArrow = false;
        effectSE = SoundManager.instance.auLaserSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Zone;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        foreach (var bm in DuelManager.battleMonsters)
        {
            if (bm.Health == 6)
                return true;
        }
        return false;
    }
    public override void Init()
    {
        base.Init();
    }
    public override void Update()
    {
        DuelManager.targetCols.Clear();
        Vector2 direc = Camera.main.ScreenToWorldPoint(Input.mousePosition) - selectMon.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        foreach (Grid grid in DuelManager.grids)
        {
            grid.SetInter(false);
        }
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = selectMon.posY - 1; i >= selectMon.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i && monster.Level>0)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[selectMon.posX, i].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = selectMon.posX + 1; i <= selectMon.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY && monster.Level > 0)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[i, selectMon.posY].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = selectMon.posY + 1; i <= selectMon.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i && monster.Level > 0)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[selectMon.posX, i].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = selectMon.posX - 1; i >= selectMon.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY && monster.Level > 0)
                        {
                            monster.SetInter(true);
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.gridAr[i, selectMon.posY].SetInter(true);
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
    }
    public override bool Check()
    {
        if (Input.GetMouseButtonDown(0))
            return DuelManager.targetCols.Count > 0;
        else
            return false;
    }
    public override void AddCod()
    {
        for (int i = DuelManager.targetCols.Count - 1; i >= 0; i--)
        {
            Collider2D collider = DuelManager.targetCols[i];
            if (collider.tag == DuelManager.monsterTag)
            {
                BattleMonster monster = collider.GetComponent<BattleMonster>();
                coords.Add(new Coord { posX = monster.posX, posY = monster.posY });
            }
            else//如果为格子
            {
                Grid grid = collider.GetComponent<Grid>();
                coords.Add(new Coord { posX = grid.xInd, posY = grid.yInd });
            }
        }
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        for (int i = coords.Count - 1; i >= 0; i--)
        {
            Coord coord = coords[i];
            if (DuelManager.gridAr[coord.posX, coord.posY].existMonster)
            {
                BattleMonster monster = DuelManager.SearchMonster(coord.posX, coord.posY);
                monster.SetHP(sourceSync, -3);
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds != null)
        {
            coords = cds;
        }
        ParticleSystem partic = GameManager.instance.auLaserEff;
        ParticleSystem.MainModule pm = partic.main;
        BattleMonster souMon = GetSource(cds);
        int origRot = -90;//特效原本的角度
        Vector3 direc = DuelManager.gridAr[coords[0].posX, coords[0].posY].transform.position - souMon.transform.position;
        float angle = Vector2.Angle(Vector2.left, direc);
        Vector3 cross = Vector3.Cross(Vector2.left, direc);
        angle *= -Mathf.Sign(cross.z);
        pm.startRotation = Mathf.PI / 180 * (angle - origRot);
        float xPM = Tool.Sign2(direc.x);
        float yPM = Tool.Sign2(direc.y);
        Vector3 posCor = new Vector2(xPM, yPM)*10;
        Vector2 instPos = souMon.transform.position + posCor;//修正位置
        DuelManager.PlayFAnim(partic.gameObject, instPos);
    }
    public override bool TransCod(Coord cod)
    {
        Vector2 direc = DuelManager.gridAr[cod.posX, cod.posY].transform.position - selectMon.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = selectMon.posY - 1; i >= selectMon.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i && monster.Level > 0)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = selectMon.posX + 1; i <= selectMon.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY && monster.Level > 0)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = selectMon.posY + 1; i <= selectMon.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i] == null)
                    break;
                if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == selectMon.posX && monster.posY == i && monster.Level > 0)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[selectMon.posX, i].Coll());
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = selectMon.posX - 1; i >= selectMon.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY] == null)
                    break;
                if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == selectMon.posY && monster.Level > 0)
                        {
                            DuelManager.targetCols.Add(monster.Coll());
                        }
                    }
                    continue;
                }
                DuelManager.targetCols.Add(DuelManager.gridAr[i, selectMon.posY].Coll());
            }
        }
        return true;
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        Vector2 direc = DuelManager.gridAr[cod.posX, cod.posY].transform.position - bm.transform.position;
        float angle = Vector2.Angle(Vector2.up, direc);
        Vector3 cross = Vector3.Cross(Vector2.up, direc);//用于判断夹角正负
        angle *= -Mathf.Sign(cross.z);//修正角度的正负值
        if ((angle > 135 && angle <= 180) || (angle <= -135 && angle >= -180))
        {
            for (int i = bm.posY - 1; i >= bm.posY - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[bm.posX, i] == null)
                    break;
                if (DuelManager.gridAr[bm.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == bm.posX && monster.posY == i && monster.Level > 0)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle > 45 && angle <= 135)
        {
            for (int i = bm.posX + 1; i <= bm.posX + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[i, bm.posY] == null)
                    break;
                if (DuelManager.gridAr[i, bm.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == bm.posY && monster.Level > 0)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle >= -45 && angle <= 45)
        {
            for (int i = bm.posY + 1; i <= bm.posY + range; i++)
            {
                if (i > 8)
                    break;
                if (DuelManager.gridAr[bm.posX, i] == null)
                    break;
                if (DuelManager.gridAr[bm.posX, i].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == bm.posX && monster.posY == i && monster.Level > 0)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        else if (angle < -45 && angle > -135)
        {
            for (int i = bm.posX - 1; i >= bm.posX - range; i--)
            {
                if (i < 0)
                    break;
                if (DuelManager.gridAr[i, bm.posY] == null)
                    break;
                if (DuelManager.gridAr[i, bm.posY].existMonster)
                {
                    foreach (BattleMonster monster in DuelManager.battleMonsters)
                    {
                        if (monster.posX == i && monster.posY == bm.posY && monster.Level > 0)
                        {
                            tgs.Add(monster);
                            continue;
                        }
                    }
                }
            }
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.RealAtk);
            if (tg.MyMonster)//打到自己人
            { sc -= BMActAI.BmPower(tg) * dama; }
            else
            { sc += BMActAI.BmPower(tg) * dama; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Cross : SkillBase
{
    int range = 2;
    public Cross()
    {
        Skill = Skill.Cross;
        name = "十字斩";
        cost = 3;
        useArrow = false;
        effectSE = SoundManager.instance.crossSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Zone;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm == sourceSync)
                continue;
            if (Mathf.Abs(bm.posX - sourceSync.posX) <= range && bm.posY == sourceSync.posY)//同一行
            {
                bm.SetHP(sourceSync, -sourceSync.RealAtk);
            }
            else if (Mathf.Abs(bm.posY - sourceSync.posY) <= range && bm.posX == sourceSync.posX)//同一列
            {
                bm.SetHP(sourceSync, -sourceSync.RealAtk);
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.crossEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        foreach (BattleMonster bm1 in DuelManager.battleMonsters)
        {
            if (bm1 == bm)
                continue;
            if (Mathf.Abs(bm1.posX - bm.posX) <= range && bm1.posY == bm.posY)//同一行
            {
                tgs.Add(bm1);
            }
            else if (Mathf.Abs(bm1.posY - bm.posY) <= range && bm1.posX == bm.posX)//同一列
            {
                tgs.Add(bm1);
            }
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.RealAtk);
            if (tg.Level > 0)
            {
                if (tg.MyMonster)//打到自己人
                { sc -= BMActAI.BmPower(tg) * dama; }
                else
                { sc += BMActAI.BmPower(tg) * dama; }
            }
            else if (tg.Level == -1)
            {
                if (tg.MyMonster)//我方基地
                {
                    sc -= 6 * dama;
                    if (tg.Health <= dama)
                    { sc -= 100; }
                }
                else//敌方基地
                {
                    sc += 6 * dama;
                    if (tg.Health <= dama)
                    { sc += 100; }
                }
            }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Explode : SkillBase
{
    public Explode()
    {
        Skill = Skill.Explode;
        name = "自爆";
        cost = 0;
        effectSE = SoundManager.instance.explodeSE;
        type = SkiType.DamaSt;
        ranType = SkiRange.Zone;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        int value = sourceSync.Health+1;
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm = DuelManager.battleMonsters[i];
            if (bm == sourceSync)
                continue;
            if (Mathf.Abs(bm.posX - sourceSync.posX) > 1 || Mathf.Abs(bm.posY - sourceSync.posY) > 1)
                continue;
            bm.SetHP(sourceSync, -value);
        }
        sourceSync.Dead2();
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.explodeEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm1 = DuelManager.battleMonsters[i];
            if (bm1 == bm)
                continue;
            if (Mathf.Abs(bm1.posX - bm.posX) > 1 || Mathf.Abs(bm1.posY - bm.posY) > 1)
                continue;
            tgs.Add(bm1);
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.Health+1);
            if (tg.Level > 0)
            {
                if (tg.MyMonster)//打到自己人
                { sc -= BMActAI.BmPower(tg) * dama; }
                else
                { sc += BMActAI.BmPower(tg) * dama; }
            }
            else if (tg.Level == -1)
            {
                if (tg.MyMonster)//我方基地
                {
                    sc -= 6 * dama;
                    if (tg.Health <= dama)
                    { sc -= 100; }
                }
                else//敌方基地
                {
                    sc += 6 * dama;
                    if (tg.Health <= dama)
                    { sc += 100; }
                }
            }
        }
        sc -= BMActAI.BmPower(bm) * bm.Health;
        codOPT.value = sc;
        return codOPT;
    }
}
public class CircleSlash : SkillBase
{
    public CircleSlash()
    {
        Skill = Skill.CircleSlash;
        name = "环击";
        cost = 1;
        effectSE = SoundManager.instance.circleSlashSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Zone;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        int value = sourceSync.RealAtk;
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm = DuelManager.battleMonsters[i];
            if (bm == sourceSync)
                continue;
            if (Mathf.Abs(bm.posX - sourceSync.posX) > 1 || Mathf.Abs(bm.posY - sourceSync.posY) > 1)
                continue;
            bm.SetHP(sourceSync, -value);
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.circleSlashEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm1 = DuelManager.battleMonsters[i];
            if (bm1 == bm)
                continue;
            if (Mathf.Abs(bm1.posX - bm.posX) > 1 || Mathf.Abs(bm1.posY - bm.posY) > 1)
                continue;
            tgs.Add(bm1);
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.RealAtk);
            if (tg.Level > 0)
            {
                if (tg.MyMonster)//打到自己人
                { sc -= BMActAI.BmPower(tg) * dama; }
                else
                { sc += BMActAI.BmPower(tg) * dama; }
            }
            else if (tg.Level == -1)
            {
                if (tg.MyMonster)//我方基地
                {
                    sc -= 6 * dama;
                    if (tg.Health <= dama)
                    { sc -= 100; }
                }
                else//敌方基地
                {
                    sc += 6 * dama;
                    if (tg.Health <= dama)
                    { sc += 100; }
                }
            }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class CircleCombat : SkillBase
{
    public CircleCombat()
    {
        Skill = Skill.CircleCombat;
        name = "高维环击";
        cost = 2;
        install = false;
        effectSE = SoundManager.instance.circleSlashSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.Zone;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        int value = sourceSync.RealAtk; 
        if (pos == My.pos)//我方使用
        {
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (bm.MyMonster)
                    continue;
                if (Mathf.Abs(bm.posX - sourceSync.posX) > 1 || Mathf.Abs(bm.posY - sourceSync.posY) > 1)
                    continue;
                bm.SetHP(sourceSync, -value);
            }
        }
        else//对手使用
        {
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (!bm.MyMonster)
                    continue;
                if (Mathf.Abs(bm.posX - sourceSync.posX) > 1 || Mathf.Abs(bm.posY - sourceSync.posY) > 1)
                    continue;
                bm.SetHP(sourceSync, -value);
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.circleCombatEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        List<BattleMonster> tgs = new List<BattleMonster>();
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm1 = DuelManager.battleMonsters[i];
            if (bm1.MyMonster)
                continue;
            if (Mathf.Abs(bm1.posX - bm.posX) > 1 || Mathf.Abs(bm1.posY - bm.posY) > 1)
                continue;
            tgs.Add(bm1);
        }
        int sc = 0;
        foreach (var tg in tgs)
        {
            int dama = BMActAI.CalDamage(bm, tg, bm.RealAtk);
            if (tg.Level > 0)
            {
                sc += BMActAI.BmPower(tg) * dama;
            }
            else if (tg.Level == -1)
            {
                sc += 6 * dama;
                if (tg.Health <= dama)
                { sc += 100; }
            }
        }
        codOPT.value = sc;
        return codOPT;
    }
}

public class Cure : SkillBase//近身治疗
{
    public Cure()
    {
        Skill = Skill.Cure;
        name = "治疗伙伴";
        cost = 0;
        effectSE = SoundManager.instance.cureSE;
        type = SkiType.Prof;
        ranType = SkiRange.R1;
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
            if (!bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Health >= bm.MaxHP || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.SetHP(sourceSync, 1);
    }
    public override void Anim(List<Coord> cds)
    {
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        if (bm2 == null)
        {
            return codOPT;
        }
        int sc = -1;
        int rec = 1;
        rec = BMActAI.CalRecov(bm, bm2, rec);
        //判断目标BM的价值
        int bm2Va = 0;
        if (rec > 0)
        {
            bm2Va = BMActAI.BmPower(bm2);
        }
        sc = bm2Va * rec;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Regenerate : SkillBase
{
    public Regenerate()
    {
        Skill = Skill.Regenerate;
        name = "再生";
        cost = 1;
        effectSE = SoundManager.instance.regenerateSE;
        type = SkiType.Prof;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.Health >= DuelManager.selectMonster.MaxHP)
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.SetHP(sourceSync, 1, Skill);
    }
    public override void Anim(List<Coord> cds)
    {
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = -1;
        int rec = 1;
        rec = BMActAI.CalRecov(bm, bm, rec);
        //判断目标BM的价值
        int bm2Va = 0;
        if (rec > 0)
        {
            bm2Va = BMActAI.BmPower(bm);
        }
        sc = bm2Va * rec;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Reborn : SkillBase
{
    public Reborn()
    {
        Skill = Skill.Reborn;
        name = "重生";
        cost = 5;
        effectSE = SoundManager.instance.rebornSE;
        type = SkiType.Prof;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.Health >= DuelManager.selectMonster.MaxHP)
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.SetHPTo(sourceSync, sourceSync.MaxHP, Skill);
    }
    public override void Anim(List<Coord> cds)
    {
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = -1;
        int rec = bm.MaxHP-bm.Health;
        rec = BMActAI.CalRecov(bm, bm, rec);
        //判断目标BM的价值
        int bm2Va = 0;
        if (rec > 0)
        {
            bm2Va = BMActAI.BmPower(bm);
        }
        sc = bm2Va * rec;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Cheer : SkillBase
{
    public Cheer()
    {
        Skill = Skill.Cheer;
        name = "重整旗鼓";
        cost = 1;
        effectSE = SoundManager.instance.cheerSE;
        type = SkiType.Prof;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.HitBaCount >= 1)
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.HitBaCount = 1;
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.cheerEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        sc += bm.RealAtk * 5;
        if(bm.Health<3)//血量不足以反击
        { sc -= 20; }
        foreach (var bm2 in DuelManager.battleMonsters)
        {
            if (bm2.ownerPos != bm.ownerPos && BMActAI.BmDist(bm, bm2) < 2)//周围有敌人
            { sc -= 5; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}

public class Contribute : SkillBase
{
    public Contribute()
    {
        Skill = Skill.Contribute;
        name = "能源贡献";
        cost = 0;
        once = true;
        install = false;
        effectSE = SoundManager.instance.contributeSE;
        type = SkiType.Prof;
        ranType = SkiRange.Ful;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.Health >= DuelManager.selectMonster.maxHealth)
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        int value = sourceSync.maxHealth - sourceSync.Health;
        if (value < 0)
        { value = 0; }
        if (pos == My.pos)//我方使用
        {
            DuelManager.MyEnergy += value;
        }
        else//对手使用
        {
            DuelManager.OppEnergy += value;
        }
        sourceSync.MaxHP = sourceSync.Health;
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.contributeEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        int value = bm.maxHealth - bm.Health;
        sc += value * 2;
        //还要考虑一些补血技能
        foreach (var bm2 in DuelManager.battleMonsters)
        {
            if (bm2.ownerPos != bm.ownerPos && BMActAI.BmDist(bm, bm2) < 2)//周围有敌人
            { sc -= 3; }
        }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Steal : SkillBase
{
    SpriteRenderer sr;
    public Steal()
    {
        Skill = Skill.Steal;
        name = "盗窃";
        cost = 0;
        install = false;
        effectSE = SoundManager.instance.stealSE;
        type = SkiType.Prof;
        ranType = SkiRange.R1;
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
            if (
                bm.MyMonster ||
                (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 ||
                bm.Level < 0 ||
                bm.Health < bm.MaxHP ||
                !bm.CanAddState(State.DamageUp)
                )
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.AddState(State.DamageUp, 1);
        if (pos == My.pos)//我方使用
        {
            DuelManager.MyCash += 4;
            DuelManager.OppCash -= 4;
        }
        else//对手使用
        {
            DuelManager.OppCash += 4;
            DuelManager.MyCash -= 4;
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        sr = Tool.CreatSprite(GameManager.instance.cashSpr);
        sr.transform.position = targetMonster.transform.position;
        Tool.ChangeSprSize(sr, 1.1f, 1.1f);
        sr.color = new Color(255, 255, 255, 0.5f);
        Sequence seq = DOTween.Sequence();
        seq.Append(sr.transform.DOMove(souMon.transform.position, 0.5f));
        seq.AppendCallback(DestroyEff);
    }
    private void DestroyEff()
    {
        if (sr != null)
        { GameObject.Destroy(sr.gameObject); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 12;
        if(DuelManager.OppCash<4)
        { sc -= 8 - DuelManager.OppCash * 2; }
        //考虑目标下回合是否能攻击、是否能使用攻击类技能
        codOPT.value = sc;
        return codOPT;
    }
}
public class Absorb : SkillBase
{
    public Absorb()
    {
        Skill = Skill.Absorb;
        name = "吸收";
        cost = 0;
        install = false;
        effectSE = SoundManager.instance.absorbSE;
        type = SkiType.DamaDe;
        ranType = SkiRange.R1;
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
            if (bm.Health != 1 || bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.sourceMon = selectMon;
        targetMonster.Dead();
        if (pos == My.pos)//我方使用
        {
            DuelManager.MyEnergy += 2;
        }
        else//对手使用
        {
            DuelManager.OppEnergy += 2;
        }
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.absorbEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 0;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 4;
        int bm2Va = BMActAI.BmPower(bm2);
        sc += bm2Va * 1;
        codOPT.value = sc;
        return codOPT;
    }
}
public class ArcaneAbsorb : SkillBase
{
    public ArcaneAbsorb()
    {
        Skill = Skill.ArcaneAbsorb;
        name = "灵子吸收";
        cost = 0;
        effectSE = SoundManager.instance.arcaneAbsorbSE;
        type = SkiType.DamaDe;
        ranType = SkiRange.Ful;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        int ener = 0;
        for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
        {
            BattleMonster bm = DuelManager.battleMonsters[i];
            if (bm.Health == 1 && bm.Level > 0)
            {
                bm.sourceMon = selectMon;
                bm.Dead();
                ener++;
            }
        }
        if (pos == My.pos)//我方使用
        {
            DuelManager.MyEnergy += ener;
        }
        else//对手使用
        {
            DuelManager.OppEnergy += ener;
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.arcaneAbsorbEff.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        foreach (var tg in DuelManager.battleMonsters)
        {
            if (tg.Level < 0)
                continue;
            if (tg.Health != 1)
                continue;
            if (tg.MyMonster)//打到自己人
            { sc -= BMActAI.BmPower(tg) * 1; }
            else
            { sc += BMActAI.BmPower(tg) * 1; }
            sc += 2;
        }
        codOPT.value = sc;
        return codOPT;
    }
}

public class Dispel : SkillBase
{
    public Dispel()
    {
        Skill = Skill.Dispel;
        name = "驱散";
        cost = 1;
        effectSE = SoundManager.instance.clearSE;
        type = SkiType.Prof;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.CalculState() <= 0 || (Mathf.Abs(battleMonster.posX - selectMon.posX) + Mathf.Abs(battleMonster.posY - selectMon.posY)) > 1)
            {
                battleMonster.SetInter(false);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.ClearState();
    }
    public override void Anim(List<Coord> cds)
    {
        //动画在ClearState里调用
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.MyMonster)
        { sc = -BMActAI.StateValue(bm2); }
        else
        { sc = BMActAI.StateValue(bm2); }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Clear : SkillBase
{
    public Clear()
    {
        Skill = Skill.Clear;
        name = "净化";
        cost = 1;
        effectSE = SoundManager.instance.clearSE;
        type = SkiType.Prof;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.selectMonster.CalculState() < 1)
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
        }
        sourceSync.ClearState();
    }
    public override void Anim(List<Coord> cds)
    {
        //动画在ClearState里调用
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        sc = -BMActAI.StateValue(bm);
        codOPT.value = sc;
        return codOPT;
    }
}
public class Purify : SkillBase
{
    public Purify()
    {
        Skill = Skill.Purify;
        name = "纯净光环";
        cost = 1;
        type = SkiType.Buff;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.Pure))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.AddState(State.Pure, 6);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        sc += SumAI.GetSkillCount(false, Skill.DisAttack);
        sc+= SumAI.GetSkillCount(false, Skill.DisMove);
        sc += SumAI.GetSkillCount(false, Skill.DisSkill);
        sc += SumAI.GetSkillCount(false, Skill.Entangle);
        sc += SumAI.GetSkillCount(false, Skill.ShockSpell);
        sc += SumAI.GetSkillCount(false, Skill.Empoison);
        sc -= (int)bm.RemState(State.Pure) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Barrier : SkillBase
{
    public Barrier()
    {
        Skill = Skill.Barrier;
        name = "防护屏障";
        cost = 2;
        type = SkiType.Buff;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.Barrier))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.AddState(State.Barrier, 3);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        foreach (var b1 in DuelManager.battleMonsters)
        {
            if(!b1.MyMonster&&b1.RealAtk>1)
            { sc += 2; }
        }
        sc -= (int)bm.RemState(State.Barrier) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DisSkill : SkillBase
{
    int turn = 3;
    public DisSkill()
    {
        Skill = Skill.DisSkill;
        name = "禁魔";
        cost = 1;
        type = SkiType.DeBuff;
        ranType = SkiRange.R3;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        int range = 3;
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (!bm.CanAddState(State.NoSkill) || bm.Level < 0)
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) <= range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) <= range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.NoSkill, turn);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanSkill())
        { sc += Mathf.Clamp(bm2.GetSkills().Count * 2, 0, DuelManager.OppEnergy); }
        sc -= (int)bm2.RemState(State.NoSkill) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DisMove : SkillBase
{
    int turn = 3;
    public DisMove()
    {
        Skill = Skill.DisMove;
        name = "断足";
        cost = 1;
        type = SkiType.DeBuff;
        ranType = SkiRange.R3;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        int range = 3;
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (!bm.CanAddState(State.NoMove) || bm.Level < 0)
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) <= range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) <= range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.NoMove, turn);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanMove())
        { sc += bm2.RealSpeed*2; }
        sc -= (int)bm2.RemState(State.NoMove) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DisAttack : SkillBase
{
    int turn = 3;
    public DisAttack()
    {
        Skill = Skill.DisAttack;
        name = "缴械";
        cost = 1;
        type = SkiType.DeBuff;
        ranType = SkiRange.R3;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        int range = 3;
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (!bm.CanAddState(State.NoAttack) || bm.Level < 0)
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) <= range && bm.posY == selectMon.posY)//同一行
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) <= range && bm.posX == selectMon.posX)//同一列
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.NoAttack, turn);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanAttack())
        { sc += bm2.RealAtk * 2; }
        sc -= (int)bm2.RemState(State.NoAttack) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class ShockSpell : SkillBase
{
    public ShockSpell()
    {
        Skill = Skill.ShockSpell;
        name = "休克魔咒";
        cost = 4;
        install = false;
        type = SkiType.DeBuff;
        ranType = SkiRange.R3;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        int range = 3;
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)//激活符合条件的棋子
        {
            if (bm.MyMonster)//不能选择自己的怪兽作为对象
                continue;
            if (!bm.CanAddState(State.Shock) || bm.Level < 0)
                continue;
            if (Mathf.Abs(bm.posX - selectMon.posX) <= range && bm.posY == selectMon.posY)
            {
                bm.SetInter(true);
            }
            else if (Mathf.Abs(bm.posY - selectMon.posY) <= range && bm.posX == selectMon.posX)
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.Shock, 3);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanSkill())
        { sc += Mathf.Clamp(bm2.GetSkills().Count * 2, 0, DuelManager.OppEnergy); }
        if (bm2.CanMove())
        { sc += bm2.RealSpeed * 2; }
        if (bm2.CanAttack())
        { sc += bm2.RealAtk * 2; }
        sc -= (int)bm2.RemState(State.Shock) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Unbodied : SkillBase
{
    public Unbodied()
    {
        Skill = Skill.Unbodied;
        name = "虚化";
        cost = 1;
        type = SkiType.Buff;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.Phantom))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.AddState(State.Phantom, 3);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        List<Skill> bmSks = bm.GetSkills();
        if (bmSks.Contains(Skill.Kill) || bmSks.Contains(Skill.DeathInform))
        { sc += 2; }
        if (bmSks.Contains(Skill.EvocateI) || bmSks.Contains(Skill.EvocateII) || bmSks.Contains(Skill.EvocateIII))
        { sc += 2; }
        sc -= (int)bm.RemState(State.Phantom) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Entangle : SkillBase
{
    int count = 2;
    public Entangle()
    {
        Skill = Skill.Entangle;
        name = "深渊缠绕";
        cost = 0;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.Detention))
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)//先禁用所有
        {
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (!bm.MyMonster && bm.CanAddState(State.Detention) && bm.Level > 0 && (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) == 1)
            {
                bm.SetInter(true);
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        sourceSync.AddState(State.Detention, count);
        targetMonster.AddState(State.Detention, count);
        targetMonster.SetHP(sourceSync, -1);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanMove())
        { sc += bm2.RealSpeed * 2; }
        if (bm2.CanAttack())
        { sc += bm2.RealAtk * 2; }
        if (bm.CanMove())
        { sc -= bm.RealSpeed; }
        if (bm.CanAttack())
        { sc -= bm.RealAtk; }
        sc += BMActAI.BmPower(bm2) * BMActAI.CalDamage(bm,bm2,1);
        sc -= (int)bm2.RemState(State.Detention) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class DazeAttack : SkillBase
{
    public DazeAttack()
    {
        Skill = Skill.DazeAttack;
        name = "眩晕攻击";
        cost = 2;
        effectSE = SoundManager.instance.stateAttackSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || !bm.CanAddState(State.Daze) || bm.Level < 0 || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.Daze, 2);
        targetMonster.SetHP(sourceSync, -sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.stateAttackEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanSkill())
        { sc += Mathf.Clamp(bm2.GetSkills().Count, 0, DuelManager.OppEnergy); }
        if (bm2.CanAttack())
        { sc += bm2.RealAtk; }
        sc += BMActAI.BmPower(bm2) * BMActAI.CalDamage(bm, bm2, bm.RealAtk);
        sc -= (int)bm2.RemState(State.Daze) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class CripAttack : SkillBase
{
    public CripAttack()
    {
        Skill = Skill.CripAttack;
        name = "断足攻击";
        cost = 2;
        effectSE = SoundManager.instance.stateAttackSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || !bm.CanAddState(State.NoMove) || bm.Level < 0 || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.NoMove, 3);
        targetMonster.SetHP(sourceSync, -sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.stateAttackEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanMove())
        { sc += bm2.RealSpeed * 2; }
        sc += BMActAI.BmPower(bm2) * BMActAI.CalDamage(bm, bm2, bm.RealAtk);
        sc -= (int)bm2.RemState(State.NoMove) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class ShockAttack : SkillBase
{
    public ShockAttack()
    {
        Skill = Skill.ShockAttack;
        name = "休克攻击";
        cost = 2;
        effectSE = SoundManager.instance.stateAttackSE;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || !bm.CanAddState(State.Shock) || bm.Level < 0 || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.Shock, 1);
        targetMonster.SetHP(sourceSync, -sourceSync.RealAtk);
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.stateAttackEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanSkill())
        { sc += Mathf.Clamp(bm2.GetSkills().Count, 0, DuelManager.OppEnergy); }
        if (bm2.CanMove())
        { sc += bm2.RealSpeed; }
        if (bm2.CanAttack())
        { sc += bm2.RealAtk; }
        sc += BMActAI.BmPower(bm2) * BMActAI.CalDamage(bm, bm2, bm.RealAtk);
        if(bm2.ContainState(State.Shock))
        { sc -= 10; }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Empoison : SkillBase
{
    public Empoison()
    {
        Skill = Skill.Empoison;
        name = "下毒";
        cost = 2;
        install = false;
        type = SkiType.DamaSt;
        ranType = SkiRange.R1;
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
            if (bm.MyMonster || !bm.CanAddState(State.NoMove) || bm.Level < 0 || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.AddState(State.Toxic, 5);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        sc += BMActAI.BmPower(bm2) * Mathf.Clamp(5, 0, bm2.Health)-1;
        sc -= (int)bm2.RemState(State.Toxic) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class HighSpeed : SkillBase
{
    public HighSpeed()
    {
        Skill = Skill.HighSpeed;
        name = "速度提升";
        cost = 1;
        type = SkiType.Buff;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.SpeedUp))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.AddState(State.SpeedUp, 3);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        if (bm.CanMove())
        { sc += 5; }
        sc -= (int)bm.RemState(State.SpeedUp) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Hasten : SkillBase
{
    int turn = 3;
    public Hasten()
    {
        Skill = Skill.Hasten;
        name = "援助加速";
        cost = 1;
        type = SkiType.Buff;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (!bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || !bm.CanAddState(State.SpeedUp) || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.AddState(State.SpeedUp, turn);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanMove())
        { sc += 5; }
        sc -= (int)bm2.RemState(State.SpeedUp) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Strong : SkillBase
{
    public Strong()
    {
        Skill = Skill.Strong;
        name = "力量提升";
        cost = 1;
        install = false;
        type = SkiType.Buff;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.DamageUp))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.AddState(State.DamageUp, 3);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        if (bm.CanAttack())
        {
            foreach (var b1 in DuelManager.battleMonsters)
            {
                if (!b1.MyMonster && BMActAI.BmDist(bm, b1) < 3)
                { sc += 2; }
            }
        }
        sc -= (int)bm.RemState(State.DamageUp) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Defend : SkillBase
{
    public Defend()
    {
        Skill = Skill.Defend;
        name = "防御";
        cost = 0;
        type = SkiType.Buff;
        ranType = SkiRange.Self;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.selectMonster.CanAddState(State.Armour))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        sourceSync.AddState(State.Armour, 1);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 3;
        if(bm.ContainState(State.Armour))
        { sc -= 10; }
        codOPT.value = sc;
        return codOPT;
    }
}
public class Protect : SkillBase
{
    int turn = 3;
    public Protect()
    {
        Skill = Skill.Protect;
        name = "援助护盾";
        cost = 1;
        type = SkiType.Buff;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (!bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || !bm.CanAddState(State.Armour) || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.AddState(State.Armour, turn);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        foreach (var b1 in DuelManager.battleMonsters)
        {
            if (!b1.MyMonster && BMActAI.BmDist(bm2, b1) < 3)
            { sc += 2; }
        }
        sc -= (int)bm2.RemState(State.Armour)*2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Train : SkillBase
{
    int turn = 3;
    public Train()
    {
        Skill = Skill.Train;
        name = "加强";
        cost = 1;
        install = false;
        type = SkiType.Buff;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (!bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || !bm.CanAddState(State.DamageUp) || bm.Level < 0)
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            else if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        targetMonster.AddState(State.DamageUp, turn);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        if (bm2.CanAttack())
        {
            foreach (var b1 in DuelManager.battleMonsters)
            {
                if (!b1.MyMonster && BMActAI.BmDist(bm2, b1) < 3)
                { sc += 2; }
            }
        }
        sc -= (int)bm2.RemState(State.DamageUp) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Secure : SkillBase
{
    public Secure()
    {
        Skill = Skill.Secure;
        name = "保卫基地";
        cost = 1;
        type = SkiType.Buff;
        ranType = SkiRange.Ful;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (!DuelManager.MyHome.CanAddState(State.Secure))
            return false;
        return true;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        if (pos == My.pos)//我方使用
        {
            DuelManager.MyHome.AddState(State.Secure, 7);
        }
        else//对手使用
        {
            DuelManager.OppHome.AddState(State.Secure, 7);
        }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 0;
        foreach (var b1 in DuelManager.battleMonsters)
        {
            if (!b1.MyMonster && BMActAI.BmDist(DuelManager.MyHome, b1) < 3)
            { sc += b1.RealAtk * 3; }
        }
        sc -= (int)DuelManager.MyHome.RemState(State.Secure) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}

public class Attract : SkillBase
{
    public Attract()
    {
        Skill = Skill.Attract;
        name = "引力";
        cost = 0;
        effectSE = SoundManager.instance.attractSE;
        type = SkiType.Move;
        ranType = SkiRange.R2;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        for (int i = selectMon.posX + 1; i <= selectMon.posX + 2; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(i, selectMon.posY);
                if (bm != null && Mathf.Abs(i - selectMon.posX) == 2 && bm.Level > 0)//如果最近的棋子距离为2
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posX - 1; i >= selectMon.posX - 2; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(i, selectMon.posY);
                if (bm != null && Mathf.Abs(i - selectMon.posX) == 2 && bm.Level > 0)
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posY + 1; i <= selectMon.posY + 2; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, i);
                if (bm != null && Mathf.Abs(i - selectMon.posY) == 2 && bm.Level > 0)
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posY - 1; i >= selectMon.posY - 2; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, i);
                if (bm != null && Mathf.Abs(i - selectMon.posY) == 2 && bm.Level > 0)
                {
                    bm.SetInter(true);
                }
                break;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        if (targetMonster.posX == sourceSync.posX)
        {
            if (targetMonster.posY - sourceSync.posY > 0)//目标怪在上
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX, sourceSync.posY + 1].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX, sourceSync.posY + 1].existMonster = true;
                targetMonster.posY = sourceSync.posY + 1;
            }
            else//目标怪在下
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX, sourceSync.posY - 1].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX, sourceSync.posY - 1].existMonster = true;
                targetMonster.posY = sourceSync.posY - 1;
            }
        }
        else if (targetMonster.posY == sourceSync.posY)
        {
            if (targetMonster.posX - sourceSync.posX > 0)//目标怪在右
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX + 1, sourceSync.posY].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX + 1, sourceSync.posY].existMonster = true;
                targetMonster.posX = sourceSync.posX + 1;
            }
            else//目标怪在左
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX - 1, sourceSync.posY].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX - 1, sourceSync.posY].existMonster = true;
                targetMonster.posX = sourceSync.posX - 1;
            }
        }
        targetMonster.AddState(State.NoMove, 1);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.attractEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        //计算战略分以及封印移动的价值
        if (bm2.CanMove() && !bm2.MyMonster)
        { sc += bm2.RealSpeed; }
        sc -= (int)bm2.RemState(State.NoMove) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}
public class Tempt : SkillBase
{
    public Tempt()
    {
        Skill = Skill.Tempt;
        name = "诱惑";
        cost = 0;
        effectSE = SoundManager.instance.temptSE;
        type = SkiType.Move;
        ranType = SkiRange.R3;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        for (int i = selectMon.posX + 1; i <= selectMon.posX + 3; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(i, selectMon.posY);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posX) > 1 && bm.Level > 0)//如果最近的棋子不是我方怪兽，且距离在2以上
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posX - 1; i >= selectMon.posX - 3; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(i, selectMon.posY);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posX) > 1 && bm.Level > 0)
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posY + 1; i <= selectMon.posY + 3; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, i);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posY) > 1 && bm.Level > 0)
                {
                    bm.SetInter(true);
                }
                break;
            }
        }
        for (int i = selectMon.posY - 1; i >= selectMon.posY - 3; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
            {
                BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, i);
                if (bm != null && !bm.MyMonster && Mathf.Abs(i - selectMon.posY) > 1 && bm.Level > 0)
                {
                    bm.SetInter(true);
                }
                break;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        if (targetMonster.posX == sourceSync.posX)
        {
            if (targetMonster.posY - sourceSync.posY > 0)//目标怪在上
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX, targetMonster.posY - 1].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX, targetMonster.posY - 1].existMonster = true;
                targetMonster.posY -= 1;
            }
            else//目标怪在下
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX, targetMonster.posY + 1].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX, targetMonster.posY + 1].existMonster = true;
                targetMonster.posY += 1;
            }
        }
        else if (targetMonster.posY == sourceSync.posY)
        {
            if (targetMonster.posX - sourceSync.posX > 0)//目标怪在右
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[targetMonster.posX - 1, sourceSync.posY].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX - 1, sourceSync.posY].existMonster = true;
                targetMonster.posX -= 1;
            }
            else//目标怪在左
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[targetMonster.posX + 1, sourceSync.posY].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX + 1, sourceSync.posY].existMonster = true;
                targetMonster.posX += 1;
            }
        }
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.temptEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        //计算战略分
        codOPT.value = sc;
        return codOPT;
    }
}
public class Repulsion : SkillBase
{
    public Repulsion()
    {
        Skill = Skill.Repulsion;
        name = "斥力";
        cost = 0;
        effectSE = SoundManager.instance.attractSE;
        type = SkiType.Move;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        return base.CanUse();
    }
    public override void Init()
    {
        base.Init();
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            battleMonster.SetInter(false);
        }
        if (selectMon.posX + 2 <= 8 && DuelManager.gridAr[selectMon.posX + 2, selectMon.posY] != null)
        {
            if (!DuelManager.gridAr[selectMon.posX + 2, selectMon.posY].existMonster)
            {
                if (DuelManager.gridAr[selectMon.posX + 1, selectMon.posY].existMonster)
                {
                    BattleMonster bm = DuelManager.SearchMonster(selectMon.posX + 1, selectMon.posY);
                    if (bm != null && bm.Level > 0)
                    {
                        bm.SetInter(true);
                    }
                }
            }
        }
        if (selectMon.posX - 2 >= 0 && DuelManager.gridAr[selectMon.posX - 2, selectMon.posY] != null)
        {
            if (!DuelManager.gridAr[selectMon.posX - 2, selectMon.posY].existMonster)
            {
                if (DuelManager.gridAr[selectMon.posX - 1, selectMon.posY].existMonster)//不能是基地
                {
                    BattleMonster bm = DuelManager.SearchMonster(selectMon.posX - 1, selectMon.posY);
                    if (bm != null && bm.Level > 0)
                    {
                        bm.SetInter(true);
                    }
                }
            }
        }
        if (selectMon.posY + 2 <= 8 && DuelManager.gridAr[selectMon.posX, selectMon.posY + 2] != null)
        {
            if (!DuelManager.gridAr[selectMon.posX, selectMon.posY + 2].existMonster)
            {
                if (DuelManager.gridAr[selectMon.posX, selectMon.posY + 1].existMonster)
                {
                    BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, selectMon.posY + 1);
                    if (bm != null && bm.Level > 0)
                    {
                        bm.SetInter(true);
                    }
                }
            }
        }
        if (selectMon.posY - 2 >= 0 && DuelManager.gridAr[selectMon.posX, selectMon.posY - 2] != null)
        {
            if (!DuelManager.gridAr[selectMon.posX, selectMon.posY - 2].existMonster)
            {
                if (DuelManager.gridAr[selectMon.posX, selectMon.posY - 1].existMonster)
                {
                    BattleMonster bm = DuelManager.SearchMonster(selectMon.posX, selectMon.posY - 1);
                    if (bm != null && bm.Level > 0)
                    {
                        bm.SetInter(true);
                    }
                }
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        if (targetMonster.posX == sourceSync.posX)
        {
            if (targetMonster.posY - sourceSync.posY > 0)//目标怪在下
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX, targetMonster.posY + 1].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX, targetMonster.posY + 1].existMonster = true;
                targetMonster.posY += 1;
            }
            else//目标怪在上
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[sourceSync.posX, targetMonster.posY - 1].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[sourceSync.posX, targetMonster.posY - 1].existMonster = true;
                targetMonster.posY -= 1;
            }
        }
        else if (targetMonster.posY == sourceSync.posY)
        {
            if (targetMonster.posX - sourceSync.posX > 0)//目标怪在右
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[targetMonster.posX + 1, sourceSync.posY].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX + 1, sourceSync.posY].existMonster = true;
                targetMonster.posX += 1;
            }
            else//目标怪在左
            {
                targetMonster.transform.DOMove(DuelManager.gridAr[targetMonster.posX - 1, sourceSync.posY].BMGrPos(), 0.5f);
                DuelManager.gridAr[targetMonster.posX, targetMonster.posY].existMonster = false;
                DuelManager.gridAr[targetMonster.posX - 1, sourceSync.posY].existMonster = true;
                targetMonster.posX -= 1;
            }
        }
        targetMonster.AddState(State.NoMove, 1);
    }
    public override void Anim(List<Coord> cds)
    {
        ParticleSystem partic = GameManager.instance.repulsionEff;
        BattleMonster souMon = GetSource(cds);
        int origRot = 180;//特效原本的角度
        Vector3 direc = CorrectRotation(partic.main, souMon, origRot);//修正角度
        DuelManager.PlayFAnim(partic.gameObject, souMon.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 0;
        //计算战略分以及封印移动的价值
        if (bm2.CanMove()&&!bm2.MyMonster)
        { sc += bm2.RealSpeed; }
        sc -= (int)bm2.RemState(State.NoMove) * 2;
        codOPT.value = sc;
        return codOPT;
    }
}

public class MoreMove : SkillBase
{
    public MoreMove()
    {
        Skill = Skill.MoreMove;
        name = "额外移动";
        cost = 1;
        type = SkiType.Move;
        ranType = SkiRange.Self;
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
            bm.SetInter(false);
        }
        for (int i = selectMon.posX + 1; i <= selectMon.posX + selectMon.RealSpeed; i++)
        {
            if (i > 8)//超出索引
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)//没有格子了
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)//被遮挡
                break;
            DuelManager.gridAr[i, selectMon.posY].SetInter(true);
        }
        for (int i = selectMon.posX - 1; i >= selectMon.posX - selectMon.RealSpeed; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[i, selectMon.posY] == null)
                break;
            if (DuelManager.gridAr[i, selectMon.posY].existMonster)
                break;
            DuelManager.gridAr[i, selectMon.posY].SetInter(true);
        }
        for (int i = selectMon.posY + 1; i <= selectMon.posY + selectMon.RealSpeed; i++)
        {
            if (i > 8)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                break;
            DuelManager.gridAr[selectMon.posX, i].SetInter(true);
        }
        for (int i = selectMon.posY - 1; i >= selectMon.posY - selectMon.RealSpeed; i--)
        {
            if (i < 0)
                break;
            if (DuelManager.gridAr[selectMon.posX, i] == null)
                break;
            if (DuelManager.gridAr[selectMon.posX, i].existMonster)
                break;
            DuelManager.gridAr[selectMon.posX, i].SetInter(true);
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
        if (DuelManager.targetCollider.tag != DuelManager.grTag)
            return false;
        targetGrid = DuelManager.targetCollider.GetComponent<Grid>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetGrid.xInd, posY = targetGrid.yInd });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster1 in DuelManager.battleMonsters)
        {
            if (battleMonster1.posX == sourceX && battleMonster1.posY == sourceY)
            {
                sourceSync = battleMonster1;
                break;
            }
        }
        DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
        targetGrid = DuelManager.gridAr[coords[0].posX, coords[0].posY];
        targetGrid.existMonster = true;
        sourceSync.AddState(State.SpeedUp, 1);
        sourceSync.posX = targetGrid.xInd;
        sourceSync.posY = targetGrid.yInd;
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster sourceMon = GetSource(cds);
        sourceMon.transform.DOMove(targetGrid.BMGrPos(), 1);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        int x = bm.posX;
        int y = bm.posY;
        bm.posX = cod.posX;//将位置设为cod位置以便判断该位置能用哪些技能
        bm.posY = cod.posY;
        int taSc = BMActAI.TactSc(bm);
        SkiOPT codOPT = new SkiOPT();
        codOPT.bm = bm;
        codOPT.cod = cod;
        codOPT.value = taSc;
        bm.posX = x;//还原bm的位置
        bm.posY = y;
        return codOPT;
    }
}
public class FriendTransf : SkillBase
{
    BattleMonster sourceMon;
    public FriendTransf()
    {
        Skill = Skill.FriendTransf;
        name = "友情传送";
        cost = 0;
        effectSE = SoundManager.instance.transfSE;
        type = SkiType.Move;
        ranType = SkiRange.Self;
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
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.MyMonster && bm != DuelManager.selectMonster && bm.Level > 0)
            {
                foreach (var grid in DuelManager.grids)
                {
                    if ((Mathf.Abs(bm.posX - grid.xInd) + Mathf.Abs(bm.posY - grid.yInd)) == 1 && !grid.existMonster)//距离为1且无怪兽
                    {
                        grid.SetInter(true);
                    }
                }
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
        if (DuelManager.targetCollider.tag != DuelManager.grTag)
            return false;
        targetGrid = DuelManager.targetCollider.GetComponent<Grid>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetGrid.xInd, posY = targetGrid.yInd });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster1 in DuelManager.battleMonsters)
        {
            if (battleMonster1.posX == sourceX && battleMonster1.posY == sourceY)
            {
                sourceSync = battleMonster1;
                break;
            }
        }
        DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
        targetGrid = DuelManager.gridAr[coords[0].posX, coords[0].posY];
        targetGrid.existMonster = true;
        sourceSync.posX = targetGrid.xInd;
        sourceSync.posY = targetGrid.yInd;
    }
    public override void Anim(List<Coord> cds)
    {
        sourceMon = GetSource(cds);
        Vector2 origScale = sourceMon.transform.localScale;
        sourceMon.seq = DOTween.Sequence();
        sourceMon.seq.Append(sourceMon.transform.DOScale(new Vector2(0f,0f), 0.5f));
        sourceMon.seq.AppendCallback(ChangePos);
        sourceMon.seq.Append(sourceMon.transform.DOScale(origScale, 0.5f));
    }
    private void ChangePos()
    {
        if(sourceMon!=null)
        { sourceMon.transform.position = targetGrid.BMGrPos(); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        int x = bm.posX;
        int y = bm.posY;
        bm.posX = cod.posX;//将位置设为cod位置以便判断该位置能用哪些技能
        bm.posY = cod.posY;
        int taSc = BMActAI.TactSc(bm);
        SkiOPT codOPT = new SkiOPT();
        codOPT.bm = bm;
        codOPT.cod = cod;
        codOPT.value = taSc;
        bm.posX = x;//还原bm的位置
        bm.posY = y;
        return codOPT;
    }
}
public class HateTransf : SkillBase
{
    BattleMonster sourceMon;
    public HateTransf()
    {
        Skill = Skill.HateTransf;
        name = "憎恨传送";
        cost = 0;
        install = false;
        effectSE = SoundManager.instance.transfSE;
        type = SkiType.Move;
        ranType = SkiRange.Self;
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
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (!bm.MyMonster && bm.Level > 0)
            {
                foreach (var grid in DuelManager.grids)
                {
                    if ((Mathf.Abs(bm.posX - grid.xInd) + Mathf.Abs(bm.posY - grid.yInd)) == 1 && !grid.existMonster)//距离为1且无怪兽
                    {
                        grid.SetInter(true);
                    }
                }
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
        if (DuelManager.targetCollider.tag != DuelManager.grTag)
            return false;
        targetGrid = DuelManager.targetCollider.GetComponent<Grid>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetGrid.xInd, posY = targetGrid.yInd });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster1 in DuelManager.battleMonsters)
        {
            if (battleMonster1.posX == sourceX && battleMonster1.posY == sourceY)
            {
                sourceSync = battleMonster1;
                break;
            }
        }
        DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
        targetGrid = DuelManager.gridAr[coords[0].posX, coords[0].posY];
        targetGrid.existMonster = true;
        sourceSync.posX = targetGrid.xInd;
        sourceSync.posY = targetGrid.yInd;
    }
    public override void Anim(List<Coord> cds)
    {
        sourceMon = GetSource(cds);
        Vector2 origScale = sourceMon.transform.localScale;
        sourceMon.seq = DOTween.Sequence();
        sourceMon.seq.Append(sourceMon.transform.DOScale(new Vector2(0f, 0f), 0.5f));
        sourceMon.seq.AppendCallback(ChangePos);
        sourceMon.seq.Append(sourceMon.transform.DOScale(origScale, 0.5f));
    }
    private void ChangePos()
    {
        if (sourceMon != null)
        { sourceMon.transform.position = targetGrid.BMGrPos(); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        int x = bm.posX;
        int y = bm.posY;
        bm.posX = cod.posX;//将位置设为cod位置以便判断该位置能用哪些技能
        bm.posY = cod.posY;
        int taSc = BMActAI.TactSc(bm);
        SkiOPT codOPT = new SkiOPT();
        codOPT.bm = bm;
        codOPT.cod = cod;
        codOPT.value = taSc;
        bm.posX = x;//还原bm的位置
        bm.posY = y;
        return codOPT;
    }
}
public class Teleport : SkillBase
{
    BattleMonster sourceMon;
    public Teleport()
    {
        Skill = Skill.Teleport;
        name = "瞬移";
        cost = 2;
        effectSE = SoundManager.instance.teleportSE;
        type = SkiType.Move;
        ranType = SkiRange.Self;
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
            bm.SetInter(false);
        }
        foreach (var grid in DuelManager.grids)
        {
            if (!grid.existMonster)
            {
                grid.SetInter(true);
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
        if (DuelManager.targetCollider.tag != DuelManager.grTag)
            return false;
        targetGrid = DuelManager.targetCollider.GetComponent<Grid>();
        return true;
    }
    public override void AddCod()
    {
        coords.Add(new Coord { posX = targetGrid.xInd, posY = targetGrid.yInd });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster1 in DuelManager.battleMonsters)
        {
            if (battleMonster1.posX == sourceX && battleMonster1.posY == sourceY)
            {
                sourceSync = battleMonster1;
                break;
            }
        }
        DuelManager.gridAr[sourceSync.posX, sourceSync.posY].existMonster = false;
        targetGrid = DuelManager.gridAr[coords[0].posX, coords[0].posY];
        targetGrid.existMonster = true;
        sourceSync.posX = targetGrid.xInd;
        sourceSync.posY = targetGrid.yInd;
    }
    public override void Anim(List<Coord> cds)
    {
        sourceMon = GetSource(cds);
        sourceMon.seq = DOTween.Sequence();
        ParentColorController pcc = ParentColorController.GetObjectPCC(sourceMon.gameObject);
        sourceMon.seq.Append(pcc.DoAllAlpha(0, 0.5f));
        sourceMon.seq.AppendCallback(ChangePos);
        sourceMon.seq.Append(pcc.DoAllAlpha(1, 0.5f));
    }
    private void ChangePos()
    {
        if (sourceMon != null)
        { sourceMon.transform.position = targetGrid.BMGrPos(); }
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        int x = bm.posX;
        int y = bm.posY;
        bm.posX = cod.posX;//将位置设为cod位置以便判断该位置能用哪些技能
        bm.posY = cod.posY;
        int taSc = BMActAI.TactSc(bm);
        SkiOPT codOPT = new SkiOPT();
        codOPT.bm = bm;
        codOPT.cod = cod;
        codOPT.value = taSc;
        bm.posX = x;//还原bm的位置
        bm.posY = y;
        return codOPT;
    }
}

public class Fusion : SkillBase
{
    public Fusion()
    {
        Skill = Skill.Fusion;
        name = "融合";
        cost = 2;
        effectSE = SoundManager.instance.fusionSE;
        type = SkiType.Sum;
        ranType = SkiRange.Cha;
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
            bm.SetInter(false);
        }
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.Level < 0 || !bm.MyMonster)
            { continue; }
            int num = 0;
            BattleMonster nei=null;//身边的怪兽
            foreach (BattleMonster b in DuelManager.battleMonsters)
            {
                if((Mathf.Abs(b.posX - bm.posX) + Mathf.Abs(b.posY - bm.posY)) == 1)
                {
                    num++;
                    nei = b;
                }
            }
            if (num != 1||nei==null)//身边是否只有一只怪
            { continue; }
            if (nei.Level < 0)
            { continue; }
            if (nei.Level >= bm.Level && !nei.MyMonster)//旁边的那只怪是否也是我方怪兽，或是低级的敌方怪兽
            { continue; }
            foreach (var fuBm in GameManager.groupDic[Group.Fusion].monsters)//与旁边的那只怪是否符合任意融合怪兽的融合素材
            {
                if (fuBm.materials == null || fuBm.materials.Count < 2)
                {
                    NetManager.AddPrint("not enough material");
                    continue; 
                }
                if (
                    (bm.Name == fuBm.materials[0].Trans() && nei.Name == fuBm.materials[1].Trans()) ||
                    (bm.Name == fuBm.materials[1].Trans() && nei.Name == fuBm.materials[0].Trans())
                    )
                {
                    bm.SetInter(true);
                    break;
                }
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
        int x = targetMonster.posX;
        int y = targetMonster.posY;
        coords.Add(new Coord { posX = x, posY = y });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (bm.posX == sourceX && bm.posY == sourceY)
            { sourceSync = bm; }
            if (bm.posX == coords[0].posX && bm.posY == coords[0].posY)
            { targetMonster = bm; }
        }
        int x = targetMonster.posX;
        int y = targetMonster.posY;
        BattleMonster nei = null;
        MonsterData fusBmData = null;
        foreach (BattleMonster b in DuelManager.battleMonsters)
        {
            if ((Mathf.Abs(b.posX - targetMonster.posX) + Mathf.Abs(b.posY - targetMonster.posY)) == 1)
            {
                nei = b;
                break;
            }
        }
        foreach (var fuBm in GameManager.groupDic[Group.Fusion].monsters)//与旁边的那只怪是否符合任意融合怪兽的融合素材
        {
            if (fuBm.materials == null || fuBm.materials.Count < 2)
            {
                continue;
            }
            if (
                (targetMonster.Name == fuBm.materials[0].Trans() && nei.Name == fuBm.materials[1].Trans()) ||
                (targetMonster.Name == fuBm.materials[1].Trans() && nei.Name == fuBm.materials[0].Trans())
                )
            {
                fusBmData = fuBm;
            }
        }
        //判断融合素材的血量是否低于上限的一半
        bool lowHalf = false;
        int hp = nei.Health + targetMonster.Health;
        int halfMax = Mathf.CeilToInt((float)(nei.MaxHP + targetMonster.MaxHP) / 2);
        if (hp < halfMax)
        { lowHalf = true; }
        //破坏target及旁边的怪兽
        targetMonster.Dead2(false);
        nei.Dead2(false);
        BattleMonster fusBm;
        if (pos == My.pos)//我方使用
        {
            fusBm = Grid.SpecialSummon(fusBmData, true, x, y);//召唤融合怪兽
        }
        else//对手使用
        {
            fusBm = Grid.SpecialSummon(fusBmData, false, x, y);
        }
        if (lowHalf)
        {
            int toHP = Mathf.CeilToInt((float)(fusBm.maxHealth) / 2);
            fusBm.SyncHP(toHP);
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds != null)
        {
            coords = cds;
        }
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.fusionEff.gameObject, DuelManager.gridAr[coords[0].posX, coords[0].posY].transform.position);
    }
}
public class EvocateI : SkillBase
{
    public EvocateI()
    {
        Skill = Skill.EvocateI;
        name = "招魂术I";
        cost = 0;
        effectSE = SoundManager.instance.evocateSE;
        type = SkiType.DamaDe;
        ranType = SkiRange.R1;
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
            if (bm.Health != 1 || bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
        int x = targetMonster.posX;
        int y = targetMonster.posY;
        coords.Add(new Coord { posX = x, posY = y });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.sourceMon = selectMon;
        targetMonster.Dead2();
        if (pos == My.pos)//我方使用
        {
            Grid.SpecialSummon(GameManager.monDataDic["骷髅兵"], true, coords[0].posX, coords[0].posY);
        }
        else//对手使用
        {
            Grid.SpecialSummon(GameManager.monDataDic["骷髅兵"], false, coords[0].posX, coords[0].posY);
        }
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.evocateIEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 5;
        int bm2Va = BMActAI.BmPower(bm2);
        sc += bm2Va * 1;
        codOPT.value = sc;
        return codOPT;
    }
}
public class EvocateII : SkillBase
{
    public EvocateII()
    {
        Skill = Skill.EvocateII;
        name = "招魂术II";
        cost = 0;
        effectSE = SoundManager.instance.evocateSE;
        type = SkiType.DamaDe;
        ranType = SkiRange.R1;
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
            if (bm.Health != 1 || bm.MyMonster || (Mathf.Abs(bm.posX - selectMon.posX) + Mathf.Abs(bm.posY - selectMon.posY)) != 1 || bm.Level < 0)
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
        int x = targetMonster.posX;
        int y = targetMonster.posY;
        coords.Add(new Coord { posX = x, posY = y });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            { sourceSync = battleMonster; }
            else if (battleMonster.posX == coords[0].posX && battleMonster.posY == coords[0].posY)
            { targetMonster = battleMonster; }
        }
        targetMonster.sourceMon = selectMon;
        targetMonster.Dead2();
        if (pos == My.pos)//我方使用
        {
            Grid.SpecialSummon(GameManager.monDataDic["地缚灵"], true, coords[0].posX, coords[0].posY);
        }
        else//对手使用
        {
            Grid.SpecialSummon(GameManager.monDataDic["地缚灵"], false, coords[0].posX, coords[0].posY);
        }
    }
    public override void Anim(List<Coord> cds)
    {
        DuelManager.PlayFAnim(GameManager.instance.evocateIIEff.gameObject, targetMonster.transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        BattleMonster bm2 = DuelManager.SearchMonster(cod.posX, cod.posY);//根据cod找到目标BM
        int sc = 6;
        int bm2Va = BMActAI.BmPower(bm2);
        sc += bm2Va * 1;
        codOPT.value = sc;
        return codOPT;
    }
}
public class EvocateIII : SkillBase
{
    public EvocateIII()
    {
        Skill = Skill.EvocateIII;
        name = "招魂术III";
        cost = 7;
        effectSE = SoundManager.instance.evocateSE;
        type = SkiType.Sum;
        ranType = SkiRange.R1;
    }
    public override bool CanUse()
    {
        if (!CheckEnergy(cost * DuelConfig.costFact))
            return false;
        if (DuelManager.CheckMonCount(true) >= DuelConfig.popul)
            return false;
        return true;
    }
    public override void Init()
    {
        base.Init();
        foreach (var grid in DuelManager.grids)
        {
            if ((Mathf.Abs(selectMon.posX - grid.xInd) + Mathf.Abs(selectMon.posY - grid.yInd)) == 1 && !grid.existMonster)//距离为1且无怪兽
            {
                grid.SetInter(true);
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
        if (DuelManager.targetCollider.tag != DuelManager.grTag)
            return false;
        targetGrid = DuelManager.targetCollider.GetComponent<Grid>();
        return true;
    }
    public override void AddCod()
    {
        int x = targetGrid.xInd;
        int y = targetGrid.yInd;
        coords.Add(new Coord { posX = x, posY = y });
    }
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        foreach (BattleMonster battleMonster in DuelManager.battleMonsters)
        {
            if (battleMonster.posX == sourceX && battleMonster.posY == sourceY)
            {
                sourceSync = battleMonster;
                break;
            }
        }
        if (pos == My.pos)//我方使用
        {
            Grid.SpecialSummon(GameManager.monDataDic["骨龙"], true, coords[0].posX, coords[0].posY);
        }
        else//对手使用
        {
            Grid.SpecialSummon(GameManager.monDataDic["骨龙"], false, coords[0].posX, coords[0].posY);
        }
    }
    public override void Anim(List<Coord> cds)
    {
        if (cds != null)
        {
            coords = cds;
        }
        DuelManager.PlayFAnim(GameManager.instance.evocateIIIEff.gameObject, DuelManager.gridAr[coords[0].posX, coords[0].posY].transform.position);
    }
    public override SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT codOPT = new SkiOPT();
        codOPT.cod = cod;
        codOPT.bm = bm;
        int sc = 24;
        //还要判断召唤位置的战略分
        codOPT.value = sc;
        return codOPT;
    }
}
public class DoomRitual : SkillBase
{
    public DoomRitual()
    {
        Skill = Skill.DoomRitual;
        name = "末日降临式";
        cost = 0;
        effectSE = SoundManager.instance.doomRitualSE;
        type = SkiType.Sp;
        ranType = SkiRange.Ful;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        bool existGod = false;
        if (pos == My.pos)//我方使用
        {
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (bm.Name == "破坏神欧利曼".Trans())
                {
                    existGod = true;
                    break;
                }
            }
            if (
                DuelManager.MyEnergy != 6 ||
                DuelManager.MyCash != 6 ||
                DuelManager.CheckMonCount(true) + DuelManager.CheckMonCount(false) != 6 ||
                existGod
                )//表效果
            {
                int dama = 0;
                for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
                {
                    BattleMonster bm = DuelManager.battleMonsters[i];
                    if (bm.MyMonster && bm.Level > 0)
                    {
                        bm.Dead();
                        dama += 2;
                    }
                }
                DuelManager.OppHome.SetHP(null, -dama);
                return;
            }
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (bm.MyMonster && bm.Level > 0)
                {
                    if (bm == sourceSync)
                    { bm.Dead2(); }
                    else
                    { bm.Dead(); }
                }
            }
            Grid.SpecialSummon(GameManager.monDataDic["破坏神欧利曼"], true, sourceX, sourceY);
            DuelManager.MyEnergy -= 6;//召唤破坏神会消耗6点能量
        }
        else//对手使用
        {
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (bm.Name == "破坏神欧利曼")
                {
                    existGod = true;
                    break;
                }
            }
            if (
                DuelManager.OppEnergy != 6 ||
                DuelManager.OppCash != 6 ||
                DuelManager.CheckMonCount(true) + DuelManager.CheckMonCount(false) != 6 ||
                existGod
                )//表效果
            {
                int dama = 0;
                for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
                {
                    BattleMonster bm = DuelManager.battleMonsters[i];
                    if (!bm.MyMonster && bm.Level > 0)
                    { 
                        bm.Dead(); 
                        dama += 2;
                    }
                }
                DuelManager.MyHome.SetHP(null, -dama);
                return;
            }
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (!bm.MyMonster && bm.Level > 0)
                {
                    if (bm == sourceSync)
                    { bm.Dead2(); }
                    else
                    { bm.Dead(); }
                }
            }
            Grid.SpecialSummon(GameManager.monDataDic["破坏神欧利曼"], false, sourceX, sourceY);
            DuelManager.OppEnergy -= 6;//召唤破坏神会消耗6点能量
        }
    }
    public override void Anim(List<Coord> cds)
    {
        BattleMonster souMon = GetSource(cds);
        DuelManager.PlayFAnim(GameManager.instance.doomRitualEff.gameObject, souMon.transform.position);
    }
}
public class SwallowTime : SkillBase
{
    public SwallowTime()
    {
        Skill = Skill.SwallowTime;
        name = "吞噬时间";
        cost = 5;
        install = false;
        type = SkiType.Sp;
        ranType = SkiRange.Ful;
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
    public override void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {
        sourceSync = DuelManager.SearchMonster(sourceX, sourceY);
        if (pos == My.pos)//我方使用
        {
            DuelManager.FreezPos = My.OppPos;
        }
        else//对手使用
        {
            DuelManager.FreezPos = My.pos;
        }
    }
}

public class OHardHit : HardHit
{
    public OHardHit()
    {
        Skill = Skill.OHardHit;
        name = "限重击";
        cost = 0;
        once = true;
        install = false;
        type = SkiType.DamaMu;
        ranType = SkiRange.R1;
    }
}
public class OMoreMove : MoreMove
{
    public OMoreMove()
    {
        Skill = Skill.OMoreMove;
        name = "限移动";
        cost = 0;
        once = true;
        install = false;
        type = SkiType.Move;
        ranType = SkiRange.Self;
    }
}
public class OShoot : Shoot
{
    public OShoot()
    {
        Skill = Skill.OShoot;
        name = "限射击";
        cost = 0;
        once = true;
        install = false;
        type = SkiType.DamaMu;
        ranType = SkiRange.R2;
    }
}
public class OMagicArrow : MagicArrow
{
    public OMagicArrow()
    {
        Skill = Skill.OMagicArrow;
        name = "限任意箭";
        cost = 0;
        once = true;
        install = false;
        type = SkiType.DamaSt;
        ranType = SkiRange.Free;
    }
}
public class OFusion : Fusion
{
    public OFusion()
    {
        Skill = Skill.OFusion;
        name = "限融合";
        cost = 0;
        once = true;
        install = false;
        type = SkiType.Sum;
        ranType = SkiRange.Cha;
    }
}
