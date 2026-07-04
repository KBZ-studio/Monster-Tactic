using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RPDManager : MonoBehaviour
{
    public static RPDManager instance;
    public static Tape tape;
    public static int dbIndex;//播放到的位置
    public static float dbTime;//上一个行动的时间点
    public static bool pause;//暂停播放
    public ToggleB pauseTB;
    public Button pyInfoBtn;

    void Start()
    {
        instance = this;
        if (My.ident != Identity.RePlay)
        {
            gameObject.SetActive(false);
            return;
        }
        DuelManager.instance.operPanel.SetActive(false);
        DuelManager.instance.skillPanel.SetActive(false);
        DuelManager.instance.endPanel.SetActive(false);
        DuelManager.instance.homePanel.SetActive(false);
        LookManager.instance.cancelBtn.gameObject.SetActive(true);
        DuelManager.instance.arrow.transform.position = GameManager.awayScrVec;
        DuelManager.instance.FindBubble();
        DuelManager.instance.FindText();
        DuelManager.instance.FindTimer();
        DuelManager.instance.SetPool();
        DuelManager.instance.InitData();
        My.pos = My.firstPosition==1?2:1;
        DuelManager.instance.SetBtn();
        HideBtns();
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
        pauseTB.gameObject.SetActive(true);
        pauseTB.act=OnPause;
        LookManager.instance.cancelBtn.onClick.AddListener(LookManager.OnCancelClick);
        dbTime = Time.time + 3;//要留出先攻特效的时间
        dbIndex = 0;
        pause = false;
        DuelManager.SetTape();//加这句防止报错
        SoundManager.audioBGM.Stop();
    }
    void Update()
    {
        if (Time.time - dbTime < 1)
            return;
        if (pause)//暂停中
            return;
        if (dbIndex >= tape.dbTape.Count)//已播放完全部行为
            return;
        AnalyDB(tape.dbTape[dbIndex]);
        dbIndex++;
        dbTime = Time.time + 1;
    }
    private static void HideBtns()
    {
        Button[] btns = FindObjectsOfType<Button>();
        foreach (var btn in btns)
        {
            if (btn != LookManager.instance.cancelBtn && btn != instance.pauseTB && btn != instance.pyInfoBtn)
            {
                btn.gameObject.SetActive(false);
            }
        }
    }
    private static void AnalyDB(DuelBehav db)
    {
        if(db.behType==BehType.Sum)
        {
            Grid.SummonMonster(GameManager.monDataDic[db.sumCmName], db.pos == My.pos, db.coords[0].posX, db.coords[0].posY);
        }
        else if (db.behType == BehType.Sk)
        {
            BattleMonster skBm = DuelManager.SearchMonster(db.skBmCod.posX, db.skBmCod.posY);
            DuelManager.instance.ActMark(skBm, db.sk, GameManager.skillDic[db.sk].name);
            GameManager.skillDic[db.sk].SyncEffect(db.pos, skBm.posX, skBm.posY, db.coords);
            GameManager.skillDic[db.sk].Anim(db.coords);
            string targetStr = "";
            if (GameManager.skillDic[db.sk].targetMonster != null)
            {
                targetStr = string.Format("目标模板A".Trans(), GameManager.skillDic[db.sk].targetMonster.Name);
            }
            else if (GameManager.skillDic[db.sk].targetGrid != null)
            { targetStr = string.Format("目标模板B".Trans(), DuelManager.IndexWork(GameManager.skillDic[db.sk].targetGrid.xInd), DuelManager.IndexWork(GameManager.skillDic[db.sk].targetGrid.yInd)); }
            string pName = "";
            if(db.pos==1)
            { pName = "玩家1".Trans(); }
            else
            { pName = "玩家2".Trans(); }
            DuelManager.AddLogText(string.Format("技能模板C".Trans(), pName,skBm.Name, GameManager.skillDic[db.sk].name.Trans(), targetStr));
            DuelManager.OppEnergy -= GameManager.skillDic[db.sk].cost * DuelConfig.costFact;
            skBm.skillEffect(skBm, GameManager.skillDic[db.sk].targetMonster, db.sk);//技能回调
            if (GameManager.skillDic[db.sk].once)
            { skBm.skills.Remove(db.sk); }
        }
        else if (db.behType == BehType.HomeSk)
        {
            DuelManager.instance.ActMark(DuelManager.OppHome, Skill.Null, GameManager.homeSkiDic[db.homeSk].name);
            GameManager.homeSkiDic[db.homeSk].SyncEffect(db.pos,db.coords);
            DuelManager.PlayFAnim(GameManager.instance.skillAnimPref, DuelManager.OppHome.transform.position); //播放特效
            string targetStr = "";
            if (GameManager.homeSkiDic[db.homeSk].targetMonster != null)
            { targetStr = string.Format("目标模板A".Trans(), GameManager.homeSkiDic[db.homeSk].targetMonster.Name); }
            else if (GameManager.homeSkiDic[db.homeSk].targetGrid != null)
            { targetStr = string.Format("目标模板B".Trans(), DuelManager.IndexWork(GameManager.homeSkiDic[db.homeSk].targetGrid.xInd), DuelManager.IndexWork(GameManager.homeSkiDic[db.homeSk].targetGrid.yInd)); }
            string pName = "";
            if (db.pos == 1)
            { pName = "玩家1".Trans(); }
            else
            { pName = "玩家2".Trans(); }
            DuelManager.AddLogText(string.Format("基地技能模板A".Trans(), pName,GameManager.homeSkiDic[db.homeSk].name.Trans(), targetStr));
            DuelManager.OppHome.SetHP(null, -GameManager.homeSkiDic[db.homeSk].cost);
            My.OppHomeSki = HomeSkill.Null;
        }
        else if (db.behType == BehType.Get)
        {
            if(GameManager.itemDic[db.item].type == ItemType.Special)//特殊条件获得的道具不需要专门同步
            { return; }
            else if (GameManager.itemDic[db.item].type == ItemType.normal)
            {
                if (db.pos == My.pos)
                {
                    DuelManager.MyShopItems.Remove(db.item);
                    DuelManager.MyCash -= GameManager.itemDic[db.item].price;
                }
                else
                {
                    DuelManager.OppShopItems.Remove(db.item);
                    DuelManager.OppCash -= GameManager.itemDic[db.item].price;
                }
            }
            else if(GameManager.itemDic[db.item].type == ItemType.Comb)
            {
                if (db.pos == My.pos)
                {
                    foreach (var needEle in GameManager.itemDic[db.item].fusElements)
                    {
                        DuelManager.MyStocks.Remove(needEle);
                    }
                }
                else
                {
                    foreach (var needEle in GameManager.itemDic[db.item].fusElements)
                    {
                        DuelManager.OppStocks.Remove(needEle);
                    }
                }
            }
            float animTime = 0.7f;
            if (db.pos == My.pos)
            {
                DuelManager.MyStocks.Add(db.item);
                DuelManager.ItemAnim(db.item, animTime, DuelManager.MyHome);
            }
            else
            {
                DuelManager.OppStocks.Add(db.item);
                DuelManager.ItemAnim(db.item, animTime, DuelManager.OppHome);
            }
            SoundManager.PlaySE(SoundManager.instance.getSE);
        }
        else if (db.behType == BehType.Use)
        {
            BattleMonster target = DuelManager.SearchMonster(db.coords[0].posX, db.coords[0].posY);
            if (GameManager.itemDic[db.item].isEquip)//装备
            {
                target.equip.Item = db.item;
            }
            else//消耗品
            {
                GameManager.itemDic[db.item].ConsumEffect(target);
            }
            string pName="";
            if (db.pos == 1)
            {
                pName = "玩家1".Trans(); 
                DuelManager.stocks1.Remove(db.item);
            }
            else
            { 
                pName = "玩家2".Trans();
                DuelManager.stocks2.Remove(db.item);
            }
            string log = string.Format("使用道具模板A".Trans(), pName, target.Name, GameManager.itemDic[db.item].Name);
            DuelManager.AddLogText(log);
            SoundManager.PlaySE(SoundManager.instance.useSE);
            DuelManager.ItemAnim(db.item, 0.7f, target);
        }
        else if (db.behType == BehType.Refresh)
        {
            if (db.pos == My.pos)
            {
                DuelManager.MyCash--;
                foreach (var item in DuelManager.MyShopItems)
                {
                    DuelManager.marketQue.Enqueue(item);
                }
                DuelManager.MyShopItems.Clear();
                for (int i = 0; i < DuelConfig.maxShopItem; i++)
                {
                    if (DuelManager.marketQue.Count < 1)
                        break;
                    Item deqItem = DuelManager.marketQue.Dequeue();
                    DuelManager.MyShopItems.Add(deqItem);
                }
            }
            else
            {
                DuelManager.OppCash--;
                foreach (var item in DuelManager.OppShopItems)
                {
                    DuelManager.marketQue.Enqueue(item);
                }
                DuelManager.OppShopItems.Clear();
                for (int i = 0; i < DuelConfig.maxShopItem; i++)
                {
                    if (DuelManager.marketQue.Count < 1)
                        break;
                    Item deqItem=DuelManager.marketQue.Dequeue();
                    DuelManager.OppShopItems.Add(deqItem);
                }
            }
        }
        else if (db.behType == BehType.EndTurn)
        {
            int toPos = db.pos == 1 ? 2 : 1;
            My.pos = db.pos;//换边
            DuelManager.instance.TurnRound(toPos, false);
        }
        else if (db.behType == BehType.DuelEnd)
        {
            My.pos = db.pos;
            DuelManager.GameOver(db.duelResult, false);
        }
    }
    public static void AnalyDB2(DuelBehav db)//给DM用来同步对手行动的方法
    {
        if (db.behType == BehType.Sum)
        {
            Grid.SummonMonster(GameManager.monDataDic[db.sumCmName], db.pos == My.pos, db.coords[0].posX, db.coords[0].posY);
        }
        else if (db.behType == BehType.Sk)
        {
            BattleMonster skBm = DuelManager.SearchMonster(db.skBmCod.posX, db.skBmCod.posY);
            DuelManager.instance.ActMark(skBm, db.sk, GameManager.skillDic[db.sk].name);
            GameManager.skillDic[db.sk].SyncEffect(db.pos,skBm.posX, skBm.posY, db.coords);
            GameManager.skillDic[db.sk].Anim(db.coords);
            string targetStr = "";
            if (GameManager.skillDic[db.sk].targetMonster != null)
            {
                targetStr = string.Format("目标模板A".Trans(), GameManager.skillDic[db.sk].targetMonster.Name);
            }
            else if (GameManager.skillDic[db.sk].targetGrid != null)
            { targetStr = string.Format("目标模板B".Trans(), DuelManager.IndexWork(GameManager.skillDic[db.sk].targetGrid.xInd), DuelManager.IndexWork(GameManager.skillDic[db.sk].targetGrid.yInd)); }
            string temp = "";
            if (db.pos == My.pos)
            { 
                temp = "技能模板A".Trans();
                DuelManager.MyEnergy -= GameManager.skillDic[db.sk].cost * DuelConfig.costFact;
            }
            else
            { 
                temp = "技能模板B".Trans();
                DuelManager.OppEnergy -= GameManager.skillDic[db.sk].cost * DuelConfig.costFact;
            }
            string log="";
            if(My.ident == Identity.Duelist)
            {
                log = string.Format(temp, skBm.Name, GameManager.skillDic[db.sk].name.Trans(), targetStr);
            }
            else
            {
                temp = "技能模板D".Trans();
                log = string.Format(temp, db.pos, skBm.Name, GameManager.skillDic[db.sk].name.Trans(), targetStr);
            }
            DuelManager.AddLogText(log);
            skBm.skillEffect(skBm, GameManager.skillDic[db.sk].targetMonster, db.sk);//技能回调
            if (GameManager.skillDic[db.sk].once)
            { skBm.skills.Remove(db.sk); }
        }
        else if (db.behType == BehType.HomeSk)
        {
            Home home;
            string temp = "";
            if (db.pos == My.pos)
            {
                temp = "基地技能模板C".Trans();
                home = DuelManager.MyHome;
                My.MyHomeSki = HomeSkill.Null;
            }
            else
            {
                temp = "基地技能模板D".Trans();
                home = DuelManager.OppHome;
                My.OppHomeSki = HomeSkill.Null;
            }
            DuelManager.instance.ActMark(home, Skill.Null, GameManager.homeSkiDic[db.homeSk].name);
            GameManager.homeSkiDic[db.homeSk].SyncEffect(db.pos, db.coords);
            DuelManager.PlayFAnim(GameManager.instance.skillAnimPref, home.transform.position); //播放特效
            home.SetHP(null, -GameManager.homeSkiDic[db.homeSk].cost);
            string targetStr = "";
            if (GameManager.homeSkiDic[db.homeSk].targetMonster != null)
            { targetStr = string.Format("目标模板A".Trans(), GameManager.homeSkiDic[db.homeSk].targetMonster.Name); }
            else if (GameManager.homeSkiDic[db.homeSk].targetGrid != null)
            { targetStr = string.Format("目标模板B".Trans(), DuelManager.IndexWork(GameManager.homeSkiDic[db.homeSk].targetGrid.xInd), DuelManager.IndexWork(GameManager.homeSkiDic[db.homeSk].targetGrid.yInd)); }
            string log = "";
            if (My.ident == Identity.Duelist)
            {
                log = string.Format(string.Format(temp, GameManager.homeSkiDic[db.homeSk].name.Trans(), targetStr));
            }
            else
            {
                temp = "基地技能模板B".Trans();
                log = string.Format(temp, db.pos, GameManager.homeSkiDic[db.homeSk].name.Trans(), targetStr);
            }
            DuelManager.AddLogText(log);
        }
        else if (db.behType == BehType.Get)
        {
            if (GameManager.itemDic[db.item].type == ItemType.Special)//特殊条件获得的道具不需要专门同步
            { return; }
            else if (GameManager.itemDic[db.item].type == ItemType.normal)
            {
                if (db.pos == My.pos)
                {
                    DuelManager.MyCash -= GameManager.itemDic[db.item].price;
                    if (My.ident != Identity.Spectator)
                    {
                        DuelManager.MyShopItems.Remove(db.item);
                        DuelManager.Display1("已购买".Trans(), Color.blue, Vector2.zero);
                    }
                }
                else
                {
                    DuelManager.OppCash -= GameManager.itemDic[db.item].price;
                    if (My.ident != Identity.Spectator)
                    {
                        DuelManager.OppShopItems.Remove(db.item);
                    }
                }
            }
            else if (GameManager.itemDic[db.item].type == ItemType.Comb)
            {
                if (db.pos == My.pos)
                {
                    foreach (var needEle in GameManager.itemDic[db.item].fusElements)
                    {
                        DuelManager.MyStocks.Remove(needEle);
                    }
                }
                else
                {
                    foreach (var needEle in GameManager.itemDic[db.item].fusElements)
                    {
                        DuelManager.OppStocks.Remove(needEle);
                    }
                }
            }
            float animTime = 0.7f;
            if (db.pos == My.pos)
            {
                DuelManager.MyStocks.Add(db.item);
                DuelManager.ItemAnim(db.item, animTime, DuelManager.MyHome);
                if (InventPan.instance != null)
                { InventPan.SetContent(); }
            }
            else
            {
                DuelManager.OppStocks.Add(db.item);
                DuelManager.ItemAnim(db.item, animTime, DuelManager.OppHome);
            }
            SoundManager.PlaySE(SoundManager.instance.getSE);
        }
        else if (db.behType == BehType.Use)
        {
            BattleMonster target = DuelManager.SearchMonster(db.coords[0].posX, db.coords[0].posY);
            GameManager.itemDic[db.item].Use(target);
            if (db.pos == My.pos)
            {
                DuelManager.MyStocks.Remove(db.item);
            }
            else
            {
                DuelManager.OppStocks.Remove(db.item);
            }
        }
        else if (db.behType == BehType.Refresh)
        {
            if (db.pos == My.pos)
            {
                DuelManager.MyCash--;
                if(My.ident!=Identity.Spectator)
                {
                    foreach (var item in DuelManager.MyShopItems)
                    {
                        DuelManager.marketQue.Enqueue(item);
                    }
                    DuelManager.MyShopItems.Clear();
                    for (int i = 0; i < DuelConfig.maxShopItem; i++)
                    {
                        if (DuelManager.marketQue.Count < 1)
                            break;
                        Item deqItem = DuelManager.marketQue.Dequeue();
                        DuelManager.MyShopItems.Add(deqItem);
                    }
                    //播放动画
                    ShopPan.RefAnim();
                    //刷新sellers
                    ShopPan.SetSellers();
                }
            }
            else
            {
                DuelManager.OppCash--;
                if (My.ident != Identity.Spectator)
                {
                    foreach (var item in DuelManager.OppShopItems)
                    {
                        DuelManager.marketQue.Enqueue(item);
                    }
                    DuelManager.OppShopItems.Clear();
                    for (int i = 0; i < DuelConfig.maxShopItem; i++)
                    {
                        if (DuelManager.marketQue.Count < 1)
                            break;
                        Item deqItem = DuelManager.marketQue.Dequeue();
                        DuelManager.OppShopItems.Add(deqItem);
                    }
                }
            }
        }
        else if (db.behType == BehType.EndTurn)
        {
            DuelManager.instance.StopCoroutine("TurnTimer");
            int toPos = db.pos == 1 ? 2 : 1;
            if (My.ident == Identity.Pract || My.ident == Identity.PVE)
            { My.pos = toPos; }
            DuelManager.instance.TurnRound(toPos, false);
        }
    }
    private static void OnPause(bool pausing)
    {
        if(pausing)
        { pause = true; }
        else
        { pause = false; }
    }
}
