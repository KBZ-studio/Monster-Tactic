using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PVEDManager : MonoBehaviour
{
    public static PVEDManager instance;
    public static int aiStep;//AiAct进行到哪一步

    void Start()
    {
        instance = this;
        if (My.ident != Identity.PVE)
        {
            gameObject.SetActive(false);
            return;
        }
        DuelManager.instance.operPanel.SetActive(false);
        DuelManager.instance.skillPanel.SetActive(false);
        DuelManager.instance.endPanel.SetActive(false);
        DuelManager.instance.homePanel.SetActive(false);
        DuelManager.instance.arrow.transform.position = GameManager.awayScrVec;
        DuelManager.instance.FindBubble();
        DuelManager.instance.FindText();
        DuelManager.instance.FindTimer();
        DuelManager.instance.SetPool();
        DuelManager.instance.InitData();
        My.pos = My.firstPosition;
        DuelManager.instance.SetBtn();
        DuelManager.camps1 = new List<CampMonster>();
        DuelManager.camps2 = new List<CampMonster>();
        DuelManager.targetCols = new List<Collider2D>();
        DuelManager.gridAr = new Grid[9, 9];
        DuelManager.battleMonsters = new List<BattleMonster>();
        DuelManager.stocks1 = new List<Item>();
        DuelManager.stocks2 = new List<Item>();
        DuelManager.instance.SetGrid();
        DuelManager.MyGD = GameManager.groupDic[My.MyGroup];
        DuelManager.OppGD = GameManager.groupDic[My.OppGroup];
        DuelManager.OppAs = GameManager.monDataDic[My.OppAsName];
        DuelManager.MyAs = GameManager.monDataDic[My.MyAsName];

        DuelManager.instance.SetCamp();
        DuelManager.instance.SetHome();
        DuelManager.instance.SetBomb();
        DuelManager.instance.PriorAnim();
        SoundManager.audioBGM.Stop();
        DuelManager.SetTape();
        DuelManager.LegacyItem(Item.Null);//要是有想添加的起始物品可以写在这里面，可用于测试
    }
    void Update()
    {
        if (My.MyAI && DuelManager.turnOwnerPos == My.pos)//轮到AI时
        {
            if (Time.time - DuelManager.effectTime >= 1 && DuelManager.dbIndex == DuelManager.tape.dbTape.Count)
            { AiAct(); }
        }
        else//轮到玩家时可以正常操作
        { PUpdate(); }
        if (Time.time - DuelManager.effectTime >= 1 && DuelManager.dbIndex < DuelManager.tape.dbTape.Count)
        {
            RPDManager.AnalyDB2(DuelManager.tape.dbTape[DuelManager.dbIndex]);
            DuelManager.dbIndex++;
            DuelManager.effectTime = Time.time;
        }
    }
    private static void PUpdate()
    {
        if (Input.GetMouseButtonDown(1))
        {
            DuelManager.instance.RightClick();
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            DuelManager.instance.arrow.transform.position = GameManager.awayScrVec;
        }
        if (DuelManager.summonMonObj != null)//选中阵营里的怪兽准备召唤
        {
            DuelManager.summonMonObj.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 9));
            return;
        }
        if (DuelManager.skill != Skill.Null)
        {
            GameManager.skillDic[DuelManager.skill].Update();
            if (GameManager.skillDic[DuelManager.skill].Check())
            {
                //声明变量来接收关键变量，防止中途被RightClick清掉
                Skill sk1 = DuelManager.skill;
                BattleMonster seMon1 = DuelManager.selectMonster;
                if (sk1 == Skill.Null || seMon1 == null)
                {
                    NetManager.AddPrint("use skill fail");
                    return;
                }
                GameManager.skillDic[sk1].AddCod();
                DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = sk1, skBmCod = new Coord { posX = seMon1.posX, posY = seMon1.posY }, pos = seMon1.ownerPos };
                db.coords = GameManager.skillDic[sk1].coords;
                DuelManager.tape.dbTape.Add(db);
                if (sk1 == Skill.Move)
                { seMon1.MoveCount -= 1; }
                else
                { seMon1.ActCount -= 1; }
                DuelManager.instance.RightClick();
            }
        }
        else if (DuelManager.homeSkill != HomeSkill.Null)
        {
            GameManager.homeSkiDic[DuelManager.homeSkill].Update();
            if (GameManager.homeSkiDic[DuelManager.homeSkill].Check())
            {
                //声明变量来接收关键变量，防止中途被RightClick清掉
                HomeSkill hs1 = DuelManager.homeSkill;
                if (hs1 == HomeSkill.Null)
                {
                    NetManager.AddPrint("use homeSkill fail");
                    return;
                }
                GameManager.homeSkiDic[hs1].AddCod();
                DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = hs1, pos = DuelManager.MyHome.ownerPos };
                db.coords = GameManager.homeSkiDic[hs1].coords;
                DuelManager.tape.dbTape.Add(db);
                DuelManager.instance.RightClick();
            }
        }
        else if (DuelManager.selectItem != Item.Null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                DuelManager.targetCollider = SkillBase.GetColl(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            }
            if (DuelManager.targetCollider != null && DuelManager.targetCollider.tag == DuelManager.monsterTag)
            {
                BattleMonster targetMon = DuelManager.targetCollider.GetComponent<BattleMonster>();
                Item seItem = DuelManager.selectItem;
                if (seItem == Item.Null || targetMon == null)
                {
                    NetManager.AddPrint("use item fail");
                    return;
                }
                DuelBehav db = new DuelBehav { behType = BehType.Use, item = seItem, pos = DuelManager.turnOwnerPos };
                db.coords.Add(new Coord { posX = targetMon.posX, posY = targetMon.posY });
                DuelManager.tape.dbTape.Add(db);
                //扣除对应机会
                DuelManager.useCount--;
                DuelManager.instance.RightClick();
            }
        }
    }
    public static void AiAct()
    {
        if (aiStep == 0)
        {
            BMActAI.DoAIHS();
            aiStep++;
        }
        else if (aiStep == 1)
        {
            SumAI.DoAISum();
            aiStep++;
        }
        else if (aiStep == 2)
        {
            BMActAI.DoAIBuy();
            aiStep++;
        }
        else if (aiStep == 3)
        {
            BMActAI.DoAIUse();
            aiStep++;
        }
        else if (aiStep == 4)
        {
            int pastCount = DuelManager.battleMonsters.Count;//原先的怪兽数量
            for (int i = DuelManager.battleMonsters.Count - 1; i >= 0; i--)
            {
                if (DuelManager.battleMonsters.Count > pastCount)//如果在这个过程中怪兽数增加了，比如进行了特召
                { i = DuelManager.battleMonsters.Count - 1; }//需要重新遍历（但还是会在某些极端情况漏怪）
                BattleMonster bm = DuelManager.battleMonsters[i];
                if (bm == null)
                { break; }
                if (bm.MyMonster && bm.Level > 0)
                {
                    if (BMActAI.DoAIAct(bm))
                    {
                        return;//DoAIAct有true时说明这步还没完成，先return回去让Update再次调用
                    }
                }
            }
            aiStep++;//如果DoAIAct都是false说明这步已经完成
        }
        else if (aiStep == 5 && DuelManager.gameResult > 10 && Time.time - DuelManager.startTime > 1)//若游戏还未结束
        {
            DuelManager.instance.EndTurnClick();
            aiStep++;
        }
    }
}
