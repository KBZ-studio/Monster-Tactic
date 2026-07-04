using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SkillBase
{
    private Skill skill = Skill.Null;
    public Skill Skill
    {
        get { return skill; }
        set
        {
            skill = value;
            if (!GameManager.skillDic.ContainsKey(skill))
            { GameManager.skillDic.Add(skill, this); }
        }
    }
    public SkiType type = SkiType.Null;
    public SkiRange ranType = SkiRange.Null;
    public bool once = false;
    public bool useArrow = true;//该技能是否需要提示箭头
    public bool install = true;//是否在技能大全里显示
    public string name;
    public string descrip;
    public int cost=0;
    public int selX;//发送Msg时使用
    public int selY;
    public List<Coord> coords;//发送Msg时使用
    public BattleMonster selectMon;
    public BattleMonster targetMonster;
    public Grid targetGrid;
    public BattleMonster sourceSync;//同步时使用
    public AudioClip effectSE=SoundManager.instance.skillSE;//使用技能时的音效

    public void Sound()
    {
        SoundManager.PlaySE(effectSE);
    }
    public virtual bool CanUse()//是否满足使用条件
    {
        return CheckEnergy(cost*DuelConfig.costFact);
    }
    public virtual void Init()
    {
        selectMon = DuelManager.selectMonster;
        selX = selectMon.posX;
        selY = selectMon.posY;
        coords = new List<Coord>();
        targetMonster = null;
        targetGrid = null;
    }
    public virtual void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            DuelManager.targetCollider = GetColl(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        }
    }
    public virtual bool Check()//是否集齐所有发动的要素
    {
        return true;
    }
    public virtual void AddCod()
    {

    }
    public virtual void SyncEffect(int pos,int sourceX, int sourceY, List<Coord> coords)//同步效果
    {
        Sound();
        SyncEffect1(pos, sourceX, sourceY, coords);
    }
    public virtual void SyncEffect1(int pos, int sourceX, int sourceY, List<Coord> coords)
    {

    }
    public virtual void Anim(List<Coord> cds)//效果动画
    {
        BattleMonster sourceMon = null;
        if (cds != null)//同步对面的技能
        { sourceMon = sourceSync; }
        else//自己使用技能
        { sourceMon = selectMon; }
        Vector3 pos;
        if (sourceMon != null)
        { pos = sourceMon.transform.position; }
        else
        { pos = new Vector3(cds[0].posX, cds[0].posY, 0); }
        DuelManager.PlayFAnim(GameManager.instance.skillAnimPref, pos);
        //这个方法能不能给个动画持续时间的返回值？
    }
    public virtual int SumVlue(MonsterData md)//电脑召唤怪兽时对技能的权衡分
    {
        int value = 10;
        if (!once)
        { value = DuelManager.MyEnergy * 3; }
        return value;
    }
    public virtual SkiOPT EvaCodValue(BattleMonster bm, Coord cod)
    {
        SkiOPT opt = new SkiOPT();
        return opt;
    }
    public virtual bool TransCod(Coord cod)
    {
        if(DuelManager.gridAr[cod.posX, cod.posY]==null)
        { NetManager.AddPrint("TrNoCod"+Skill.ToString()); }
        DuelManager.targetCollider= GetColl(DuelManager.gridAr[cod.posX,cod.posY].transform.position);
        if (DuelManager.targetCollider == null)
        { return false; }
        else
        { return true; }
    }
    public SkiOPT CompareCods(BattleMonster bm, List<Coord> cods)
    {
        SkiOPT bestOpt = new SkiOPT();
        bestOpt.value = -100;
        foreach (var cod in cods)
        {
            SkiOPT opt1 = EvaCodValue(bm, cod);
            if (opt1.value > bestOpt.value)
            {
                bestOpt = opt1;
            }
        }
        if(Skill==Skill.Move)
        {
            Coord cord = new Coord { posX = bm.posX, posY = bm.posY };
            SkiOPT opt0= EvaCodValue(bm, cord);//原位置的分数
            if(bestOpt.param1>=opt0.param1)//若技能分比原位置技能分高
            {
                bestOpt.value = bestOpt.param1 + bestOpt.param2 - opt0.param2;
            }
            else
            {
                bestOpt.value = bestOpt.value-opt0.value;
            }
        }
        else if (
            Skill == Skill.MoreMove ||
            Skill == Skill.FriendTransf ||
            Skill == Skill.HateTransf ||
            Skill == Skill.Teleport ||
            Skill == Skill.OMoreMove
            )//移动类行为需要和原位置进行分数对比
        {
            Coord cord = new Coord { posX = bm.posX, posY = bm.posY };
            SkiOPT opt0 = EvaCodValue(bm, cord);//原位置的分数
            bestOpt.value = bestOpt.value - opt0.value;
        }
        return bestOpt;
    }
    public BattleMonster GetSource(List<Coord> cds)
    {
        if (cds != null)
        {
            return sourceSync;
        }
        else
        {
            return selectMon;
        }
    }
    public Vector3 CorrectRotation(ParticleSystem.MainModule pm, BattleMonster souMon, int origRot = 180)//根据怪兽位置修正技能特效的方向
    {
        Vector3 direc = targetMonster.transform.position - souMon.transform.position;//计算target到source之间的夹角
        float angle = Vector2.Angle(Vector2.left, direc);
        Vector3 cross = Vector3.Cross(Vector2.left, direc);
        angle *= -Mathf.Sign(cross.z);
        pm.startRotation = Mathf.PI / 180 * (angle - origRot);
        return direc;
    }
    public static bool CheckEnergy(int threshold)
    {
        if (DuelManager.MyEnergy >= threshold)
            return true;
        else
            return false;
    }
    public static Collider2D GetColl(Vector3 posit)
    {
        Vector2 mousePos = new Vector2(posit.x, posit.y);//传入的参数已转化为世界坐标
        int xInd = (int)((mousePos.x - Grid.xStart + Grid.xSpacing / 2) / Grid.xSpacing);
        int yInd = (int)((mousePos.y - Grid.yStart + Grid.ySpacing / 2) / Grid.ySpacing);
        if (xInd < 0 || xInd > 8 || yInd < 0 || yInd > 8)//确保光标所在格子不超出索引
        { return null; }
        if (DuelManager.gridAr[xInd, yInd] == null)//刚好点到四个角上的空白部分
        { return null; }
        if (DuelManager.gridAr[xInd, yInd].existMonster)
        {
            BattleMonster bm = DuelManager.SearchMonster(xInd, yInd);
            if (bm != null && bm.interact)//返回格子上怪兽的col
            { return bm.Coll(); }
        }
        if (DuelManager.gridAr[xInd, yInd].interact)//如果格子可交互
        { return DuelManager.gridAr[xInd, yInd].Coll(); }
        return null;
    }
}
