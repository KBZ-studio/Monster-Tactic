using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampAsMon : CampMonster
{
    private void OnMouseEnter()
    {
        if (My.ident == Identity.Spectator)//观战时不显示
            return;
        if (!IsMy && My.ident != Identity.RePlay)//决斗时敌方数据不显示
        {
            DuelManager.SetInfoText("对手外援".Trans()); return;
        }
        if (My.MyAI)//AI的不显示
            return;
        if (My.ident != Identity.RePlay)
        { sprParent.transform.DOLocalMoveX(PosOffset, 0.5f); }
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
        sprParent.gameObject.SetActive(false);//隐藏待选区
        foreach (Grid grid in DuelManager.grids)
        {
            if (grid.yInd < 2 || grid.yInd > 6)
                continue;
            if (SummonXIndex == 0)
            {
                if (grid.xInd <= SummonXIndex + monsterData.speed && !grid.existMonster)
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
}
