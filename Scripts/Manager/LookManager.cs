using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LookManager : MonoBehaviour
{
    public static LookManager instance;
    public static bool haveSync;//之前是否同步过Situ
    public Button cancelBtn;
    public Text waitText;

    private void Start()
    {
        instance = this;
        if (My.ident != Identity.Spectator)//如果不是旁观者
        {
            gameObject.SetActive(false);
            return;
        }
        haveSync = false;
        DuelManager.MyCamps = new List<CampMonster>();
        DuelManager.OppCamps = new List<CampMonster>();
        DuelManager.gridAr = new Grid[9, 9];
        DuelManager.battleMonsters = new List<BattleMonster>();
        DuelManager.instance.SetPool();
        DuelManager.instance.FindTimer();
        DuelManager.instance.SetGrid();
        InitData();
        DestUI();
        HideBtns();
        cancelBtn.gameObject.SetActive(true);
        waitText.gameObject.SetActive(true);
        waitText.text = "等待同步...";
        cancelBtn.onClick.AddListener(OnCancelClick);
        My.State = PlayState.LookBy;
    }
    void Update()
    {
        if (Time.time - DuelManager.effectTime >= 1 && DuelManager.dbIndex < DuelManager.tape.dbTape.Count)
        {
            RPDManager.AnalyDB2(DuelManager.tape.dbTape[DuelManager.dbIndex]);
            DuelManager.dbIndex++;
            DuelManager.effectTime = Time.time;
        }
    }

    public static void GameOver()
    {
        instance.waitText.gameObject.SetActive(true);
        instance.waitText.text = "观看的对战已结束".Trans();
        My.actorID1 = 0;
        My.actorID2 = 0;
    }
    private static void HideBtns()
    {
        Button[] btns = FindObjectsOfType<Button>();
        foreach (var btn in btns)
        {
            if(btn!=instance.cancelBtn)
            {
                btn.gameObject.SetActive(false);
            }
        }
    }
    private static void DestUI()
    {
        Destroy(DuelManager.instance.homePanel);
        Destroy(DuelManager.instance.operPanel);
    }
    public static void OnCancelClick()
    {
        //重置旁观相关参数（如果有）
        SceneManager.LoadScene(GameManager.GetLastSceName(2));
    }
    public static void SyncSitu(Situation situ)//同步场景信息
    {
        instance.waitText.gameObject.SetActive(false);
        haveSync = true;
        if (situ.over)
        {
            GameOver();
            return;
        }
        My.pos = situ.myPos;
        My.at1Pos = situ.myPos;
        DuelManager.instance.FindText();
        DuelManager.cash1 = situ.cash1;
        DuelManager.cash2 = situ.cash2;
        DuelManager.energy1 = situ.energy1;
        DuelManager.energy2 = situ.energy2;
        DuelManager.SetCash(DuelManager.MyCash,true);
        DuelManager.SetCash(DuelManager.OppCash,false);
        DuelManager.SetEnergy(DuelManager.MyEnergy,true);
        DuelManager.SetEnergy(DuelManager.OppEnergy,false);
        DuelManager.mon2Count1 = situ.mon2Count1;
        DuelManager.mon2Count2 = situ.mon2Count2;
        My.group1 = situ.group1;
        My.group2 = situ.group2;
        My.homeSki1 = situ.homeSki1;
        My.homeSki2 = situ.homeSki2;
        My.actorID2 = situ.oppID;
        My.asName1 = situ.asName1;
        My.asName2 = situ.asName2;
        DuelManager.stocks1 = situ.inventItems1;
        DuelManager.stocks2 = situ.inventItems2;
        SyncBM(situ);
        SyncCM(situ);
    }
    private static void SyncBM(Situation situ)
    {
        foreach (var info in situ.bmInfos)
        {
            if (info.level == -1)//基地
            {
                GroupData groupData = null;
                foreach (var gd in GameManager.groupDic.Values)
                {
                    if (info.name == gd.name)
                    {
                        groupData = gd;
                        break;
                    }
                }
                MonsterData data = new MonsterData { level = -1, name = info.name, sprite = groupData.sprite, health = groupData.homeHealth };
                GameObject homeOb = Instantiate(DuelManager.instance.homePref, DuelManager.gridAr[info.posX, info.posY].BMGrPos(), Quaternion.identity);
                Home home = homeOb.GetComponent<Home>();
                home.MonsterData = data;
                home.posX = info.posX;
                home.posY = info.posY;
                home.MaxHP = info.maxHealth;
                home.SyncHP(info.health);
                for (int i = 0; i <= info.sts.Length - 1; i++)
                {
                    if (info.sts[i] != State.Null)
                    {
                        home.bmSts[i].SyncState(info.sts[i], info.stCounts[i]);
                    }
                }
                home.ownerPos = info.ownerPos;
                SpriteRenderer homeSprRen = homeOb.transform.Find("sprite").GetComponent<SpriteRenderer>();
                float sizeX = 1.1f;
                float sizeY = 1.1f;
                float xSca = sizeX / (homeSprRen.bounds.size.x / homeSprRen.transform.localScale.x);
                float ySca = sizeY / (homeSprRen.bounds.size.y / homeSprRen.transform.localScale.y);
                homeSprRen.transform.localScale = new Vector2(xSca, ySca);
                if (home.MyMonster)
                { DuelManager.MyHome = home; }
                else
                { DuelManager.OppHome = home; }
                DuelManager.battleMonsters.Add(home);
                DuelManager.gridAr[info.posX, info.posY].existMonster = true;
            }
            else if (info.level == -2)//炸弹
            {
                MonsterData data = new MonsterData { level = -2, name = "定时炸弹", health = Bomb.maxHealth };
                GameObject bombObj = Instantiate(DuelManager.instance.bombPref, DuelManager.gridAr[Bomb.x, Bomb.y].BMGrPos(), Quaternion.identity);
                Bomb bomb1 = bombObj.GetComponent<Bomb>();
                bomb1.MonsterData = data;
                bomb1.posX = Bomb.x;
                bomb1.posY = Bomb.y;
                bomb1.ownerPos = 0;
                bomb1.SyncHP(info.health);
                bomb1.SyncState(info.sleeping, info.stCounts[0]);
                DuelManager.bomb = bomb1;
                DuelManager.gridAr[Bomb.x, Bomb.y].existMonster = true;
            }
            else//怪兽
            {
                MonsterData md = GameManager.monDataDic[info.name];
                GameObject bmObject = Instantiate(DuelManager.instance.battleMonsterPref, DuelManager.gridAr[info.posX, info.posY].BMGrPos(), Quaternion.identity);

                BattleMonster bm = bmObject.GetComponent<BattleMonster>();
                DuelManager.battleMonsters.Add(bm);
                bm.ownerPos = info.ownerPos;
                bm.posX = info.posX;
                bm.posY = info.posY;
                bm.MonsterData = md;
                DuelManager.gridAr[info.posX, info.posY].existMonster = true;
                bm.MaxHP = info.maxHealth;
                bm.SyncHP(info.health);
                bm.atk = info.damage;
                bm.speed = info.speed;
                bm.HitBaCount = info.hitBaCount;
                bm.HBCost = info.hbCost;
                bm.skills = info.skills;
                for (int i = 0; i <= info.sts.Length - 1; i++)
                {
                    if (info.sts[i] != State.Null)
                    {
                        bm.bmSts[i].SyncState(info.sts[i], info.stCounts[i]);
                    }
                }
                bm.equip.SyncEquip(info.equip);

                SpriteRenderer monSpriteRen = bmObject.transform.Find("sprite").GetComponent<SpriteRenderer>();
                //自动缩放
                float scaleX = bmObject.transform.localScale.x;
                float scaleY = bmObject.transform.localScale.y;
                float sizeX = 1.1f;
                float sizeY = 1.1f;
                float xSca = sizeX / monSpriteRen.bounds.size.x;
                float ySca = sizeY / monSpriteRen.bounds.size.y;
                monSpriteRen.transform.localScale = new Vector2(xSca * scaleX, ySca * scaleY);

                if (bm.ownerPos == 1)
                { bm.frameRen.color = Color.red; }
                else
                { bm.frameRen.color = Color.blue; }
            }
        }
    }
    private static void SyncCM(Situation situ)
    {
        float posY = CampMonster.posY;//第一个camp的高度
        float ySpacing = CampMonster.ySpacing;
        float sizeX = CampMonster.sizeX;//图片大小
        float sizeY = CampMonster.sizeY;
        float sizeX2 = CampMonster.sizeX2;//外援图片大小
        float sizeY2 = CampMonster.sizeY2;
        foreach (GroupData groupData in GameManager.instance.groupList.groups)
        {
            if (groupData.group == situ.group1)
            {
                float y = posY;
                foreach (MonsterData monsterData in groupData.monsters)
                {
                    if (monsterData.level == 3&&!situ.cp3ret1)
                    { continue; }
                    GameObject gameObject = Instantiate(DuelManager.instance.campMonPref);
                    CampMonster campMonster = gameObject.GetComponent<CampMonster>();
                    campMonster.ownerPos = 1;
                    campMonster.monsterData = monsterData;
                    SpriteRenderer spriteRenderer = campMonster.spr;
                    spriteRenderer.sprite = monsterData.sprite;
                    gameObject.transform.position = new Vector2(CampMonster.posX1, y);
                    float xScaM = 4 / spriteRenderer.sprite.bounds.size.x;
                    float yScaM = 4 / spriteRenderer.sprite.bounds.size.y;
                    spriteRenderer.transform.localScale = new Vector2(xScaM, yScaM);//在整体缩放之前需先对怪兽图单独缩放
                    //自动缩放
                    float xSca = sizeX / (spriteRenderer.sprite.bounds.size.x * xScaM);
                    float ySca = sizeY / (spriteRenderer.sprite.bounds.size.y * yScaM);
                    campMonster.sprParent.localScale = new Vector2(xSca, ySca);

                    DuelManager.camps1.Add(campMonster);
                    y -= ySpacing;
                }
                if (situ.asName1 != "")
                {
                    GameObject gameObject2 = Instantiate(DuelManager.instance.campAsPref);
                    CampAsMon campAs = gameObject2.GetComponent<CampAsMon>();
                    campAs.ownerPos = 1;
                    campAs.monsterData = GameManager.monDataDic[situ.asName1];
                    SpriteRenderer spriteRenderer2 = campAs.spr;
                    gameObject2.transform.position = new Vector2(CampMonster.posX1, y);
                    //自动缩放
                    float xSca2 = sizeX2 / spriteRenderer2.sprite.bounds.size.x;
                    float ySca2 = sizeY2 / spriteRenderer2.sprite.bounds.size.y;
                    campAs.sprParent.localScale = new Vector2(xSca2, ySca2);
                    DuelManager.camps1.Add(campAs);
                }
            }
            if (groupData.group == situ.group2)
            {
                float y = posY;
                foreach (MonsterData monsterData in groupData.monsters)
                {
                    if (monsterData.level == 3 && !situ.cp3ret2)
                    { continue; }
                    GameObject gameObject = Instantiate(DuelManager.instance.campMonPref);
                    CampMonster campMonster = gameObject.GetComponent<CampMonster>();
                    campMonster.ownerPos = 2;
                    campMonster.monsterData = monsterData;
                    SpriteRenderer spriteRenderer = campMonster.spr;
                    spriteRenderer.sprite = monsterData.sprite;
                    gameObject.transform.position = new Vector2(CampMonster.posX2, y);
                    float xScaM = 4 / spriteRenderer.sprite.bounds.size.x;
                    float yScaM = 4 / spriteRenderer.sprite.bounds.size.y;
                    spriteRenderer.transform.localScale = new Vector2(xScaM, yScaM);//在整体缩放之前需先对怪兽图单独缩放
                    //自动缩放
                    float xSca = sizeX / (spriteRenderer.sprite.bounds.size.x * xScaM);
                    float ySca = sizeY / (spriteRenderer.sprite.bounds.size.y * yScaM);
                    campMonster.sprParent.localScale = new Vector2(xSca, ySca);

                    DuelManager.camps2.Add(campMonster);
                    y -= ySpacing;
                }
                if (situ.asName2 != "")
                {
                    GameObject gameObject2 = Instantiate(DuelManager.instance.campAsPref);
                    CampAsMon campAs = gameObject2.GetComponent<CampAsMon>();
                    campAs.ownerPos = 2;
                    campAs.monsterData = GameManager.monDataDic[situ.asName2];
                    SpriteRenderer spriteRenderer2 = campAs.spr;
                    gameObject2.transform.position = new Vector2(CampMonster.posX2, y);
                    //自动缩放
                    float xSca2 = sizeX2 / spriteRenderer2.sprite.bounds.size.x;
                    float ySca2 = sizeY2 / spriteRenderer2.sprite.bounds.size.y;
                    campAs.sprParent.localScale = new Vector2(xSca2, ySca2);
                    DuelManager.camps2.Add(campAs);
                }
            }
        }
    }
    private static void InitData()
    {
        DuelManager.effectTime = 0;
        DuelManager.dbIndex = 0;
        DuelManager.tape = new Tape();
        DuelManager.tape.dbTape = new List<DuelBehav>();
        DuelManager.recMsgDic = new Dictionary<int, MsgBase>();//防止因为recMsgDic里的残留导致接收的Msg不能Fire的情况
    }
}
