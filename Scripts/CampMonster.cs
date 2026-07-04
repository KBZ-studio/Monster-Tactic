using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

public class CampMonster : MonoBehaviour
{
    public static float posY = 4;//第一个camp的高度
    public static float posX1=-9;//1号位的posX
    public static float posX2=9;
    public static float posX01 = -13;//动画开始前的posX
    public static float posX02 = 13;
    public static float ySpacing = 1.5f;//图片间距
    public static float sizeX = 1.333f;//图片大小
    public static float sizeY = 1.333f;
    public static float sizeX2 = 1;//外援图片大小
    public static float sizeY2 = 1;
    public MonsterData monsterData;//在DuelManager中设置
    public float PosOffset//鼠标移入时的位移
    {
        get
        {
            return gameObject.transform.position.x < 0 ? 0.5f : -0.5f;
        }
    }
    public static int SummonXIndex//可召唤区的X索引
    {
        get
        {
            return My.pos == 1 ? 0 : 8;//是召唤在左边还是右边
        }
    }
    public int ownerPos;
    public bool IsMy
    {
        get
        {
            if (ownerPos == My.pos)
            { return true; }
            else
            { return false; }
        }
        set
        {
            if (value == true)
            { ownerPos = My.pos; }
            else
            { ownerPos = My.pos == 1 ? 2 : 1; }
        }
    }
    public Transform sprParent;//所有图片的父级
    public SpriteRenderer spr;//怪兽图
    public SpriteRenderer lockSpr;//三级怪上锁图

    private void Awake()
    {
        sprParent = transform.Find("SprParent");
        spr = transform.Find("SprParent/sprite").GetComponent<SpriteRenderer>();
    }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
    private void OnMouseEnter()
    {
        if (My.ident != Identity.Spectator && My.ident != Identity.RePlay && IsMy && !My.MyAI)
        {
            sprParent.transform.DOLocalMoveX(PosOffset, 0.5f);
        }
        string skillStr = "";
        if (monsterData.skills.Count > 0)
        {
            skillStr = "技能".Trans() + ":";
            for (int i = 0; i < monsterData.skills.Count; i++)
            {
                skillStr += string.Format("[{0}]", GameManager.skillDic[monsterData.skills[i]].name.Trans()); 
                if (i >= monsterData.skills.Count - 1)
                { skillStr += "."; }
                else
                { skillStr += "、"; }
            }
        }
        string costStr = "";
        if (monsterData.level == 1)
        {
            costStr = string.Format("召唤消耗模板A".Trans(), DuelConfig.sumHPL1, DuelManager.DieCash(monsterData));
        }
        else if (monsterData.level == 2)
        {
            if (IsMy)
            { costStr = string.Format("召唤消耗模板B".Trans(), monsterData.sumEner + DuelManager.MyMon2Count, DuelManager.DieCash(monsterData)); }
            else
            { costStr = string.Format("召唤消耗模板B".Trans(), monsterData.sumEner + DuelManager.OppMon2Count, DuelManager.DieCash(monsterData)); }
        }
        else if (monsterData.level == 3)
        {
            costStr = string.Format("召唤消耗模板C".Trans(), DuelConfig.unlockHP, monsterData.sumEner, DuelManager.DieCash(monsterData));
        }
        string autoStr = "";
        if (monsterData.bornSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "战吼".Trans() + ":" + GameManager.autoEffDic[monsterData.bornSkill].descrip.Trans(); }
        if (monsterData.deSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "亡语".Trans() + ":" + GameManager.autoEffDic[monsterData.deSkill].descrip.Trans(); }
        string s = string.Format("怪兽信息模板A".Trans(), monsterData.name.Trans(), monsterData.level, monsterData.health, monsterData.atk, monsterData.focus, monsterData.speed, skillStr, autoStr, costStr);
        DuelManager.SetInfoText(s);
    }
    private void OnMouseExit()
    {
        if (My.ident != Identity.Spectator && IsMy && !My.MyAI)
        {
            sprParent.transform.DOLocalMoveX(0, 0.5f);
        }
    }
    private void OnMouseDown()
    {
        if (My.MyAI)
            return;
        if (!CanSum(this))
            return;
        DuelManager.instance.RightClick();

        GameObject gameObject = Instantiate(DuelManager.instance.sumMonPref);
        SpriteRenderer spriteRen = gameObject.GetComponent<SummonMon>().spriteRenderer;
        spriteRen.sprite = monsterData.sprite;

        DuelManager.summonMonObj = gameObject;
        DuelManager.summonMonData = monsterData;

        //自动缩放
        float sizeX = 0.9f;
        float sizeY = 0.9f;
        float xSca = sizeX / spriteRen.sprite.bounds.size.x;
        float ySca = sizeY / spriteRen.sprite.bounds.size.y;
        spriteRen.transform.localScale = new Vector2(xSca, ySca);

        if(monsterData.level<3)//准备召唤通常怪时，待选区先半透明
        { spr.color = new Color(1, 1, 1, 0.5f); }
        else if (monsterData.level == 3)//准备召唤3级怪时，待选区会隐藏
        { sprParent.gameObject.SetActive(false); }
        foreach (Grid grid in DuelManager.grids)
        {
            if (grid.yInd < 2 || grid.yInd > 6)
                continue;
            if(SummonXIndex==0)
            {
                if (grid.xInd <= SummonXIndex+monsterData.speed && !grid.existMonster)
                {
                    grid.SetInter(true);
                }
            }
            else
            {
                if (grid.xInd >= SummonXIndex - monsterData.speed && !grid.existMonster)
                {
                    grid.SetInter(true);
                }
            }
        }
    }
    public static bool CanSum(CampMonster camp)
    {
        if (EventSystem.current.IsPointerOverGameObject())//防止点击UI时穿透
            return false;
        if (My.ident == Identity.RePlay || My.ident == Identity.Spectator)
            return false;
        if (!camp.IsMy)
            return false;
        if (!DuelManager.MyTurn)
            return false;
        if (camp.lockSpr.gameObject.activeInHierarchy)
        {
            DuelManager.Display1("该怪兽未解锁".Trans(), Color.black, Vector2.zero);
            return false;
        }
        if ((camp.monsterData.level == 2 && DuelManager.MyEnergy < camp.monsterData.sumEner + DuelManager.MyMon2Count) || (camp.monsterData.level == 3 && DuelManager.MyEnergy < camp.monsterData.sumEner))
        {
            DuelManager.Display1("召唤能量不足".Trans(), Color.black, Vector2.zero);
            return false;
        }
        if (DuelManager.sumCount < 1)
        {
            DuelManager.Display1("本回合已无法再进行召唤".Trans(), Color.black, Vector2.zero);
            return false;
        }
        if (DuelManager.CheckMonCount(true) >= DuelConfig.popul)
        {
            DuelManager.Display1("已达到人口上限".Trans(), Color.black, Vector2.zero);
            return false;
        }
        return true;
    }
}
