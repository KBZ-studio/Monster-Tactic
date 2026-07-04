using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;
using System.IO;
using Newtonsoft.Json;
using System.Linq;
using Steamworks;
using TMPro;

public class DuelManager : MonoBehaviour
{
    public static DuelManager instance;
    public GameObject duelLog;//牌局
    public Text logText;
    public TMP_Text infoTMP;
    public GameObject hudPref;
    public GameObject getAnimPref;//获得物品时的动画
    public GameObject campMonPref;//待选牌预制体
    public GameObject campAsPref;//待选外援预制体
    public GameObject battleMonsterPref;
    public GameObject homePref;
    public GameObject bombPref;
    public GameObject skillCellPref;//单个技能
    public GameObject actTextPref;//技能提示
    public GameObject gridPref;//格子
    public GameObject sumMonPref;//准备召唤的怪兽预制体
    public GameObject operPanel;
    public GameObject homePanel;
    public GameObject skillPanel;
    public GameObject shopPanel;
    public GameObject inventPanel;
    public GameObject endPanel;//对局结束时的面板
    public GameObject tapePanel;//保存录像时的面板
    public GameObject pyInfoPan;//对战双方信息面板
    public GameObject menuPan;
    public GameObject arrow;//光标移到格子或怪兽上的提示箭头
    public static string grTag = "Grid";
    public static string monsterTag = "Monster";
    public static Text enerText1;
    public static Text enerText2;
    public static Text cashText1;
    public static Text cashText2;
    public static Text MyEnerText
    {
        get
        {
            if(My.pos==1)
            { return enerText1; }
            else
            { return enerText2; }
        }
        set
        {
            if (My.pos == 1)
            { enerText1=value; }
            else
            { enerText2=value; }
        }
    }
    public static Text OppEnerText
    {
        get
        {
            if (My.pos == 1)
            { return enerText2; }
            else
            { return enerText1; }
        }
        set
        {
            if (My.pos == 1)
            { enerText2 = value; }
            else
            { enerText1 = value; }
        }
    }
    public static Text MyCashText
    {
        get
        {
            if (My.pos == 1)
            { return cashText1; }
            else
            { return cashText2; }
        }
        set
        {
            if (My.pos == 1)
            { cashText1 = value; }
            else
            { cashText2 = value; }
        }
    }
    public static Text OppCashText
    {
        get
        {
            if (My.pos == 1)
            { return cashText2; }
            else
            { return cashText1; }
        }
        set
        {
            if (My.pos == 1)
            { cashText2 = value; }
            else
            { cashText1 = value; }
        }
    }
    public static Timer timer1;//1号位的计时器
    public static Timer timer2;//2号位的计时器
    public static List<CampMonster> camps1;
    public static List<CampMonster> camps2;
    public static List<CampMonster> MyCamps
    {
        get
        {
            if (My.pos == 1)
            { return camps1; }
            else
            { return camps2; }
        }
        set
        {
            if (My.pos == 1)
            { camps1 = value; }
            else
            { camps2 = value; }
        }
    }
    public static List<CampMonster> OppCamps
    {
        get
        {
            if (My.pos == 1)
            { return camps2; }
            else
            { return camps1; }
        }
        set
        {
            if (My.pos == 1)
            { camps2 = value; }
            else
            { camps1 = value; }
        }
    }
    public static List<Grid> grids;
    public static Grid[,] gridAr;
    public static List<BattleMonster> battleMonsters;
    public static ObjectPool hudPool;//HUD对象池
    public static ObjectPool atPool;//技能提示对象池
    public static ObjectPool getAnimPool;//获得物品提示池
    public static ObjectPool skillCellPool;//单个技能模块池
    public List<Sprite> gridSprites;
    private Button endTurnBtn1;
    private Button shopBtn1;
    private Button inventBtn1;
    private Button endTurnBtn2;
    private Button shopBtn2;
    private Button inventBtn2;
    public Button MyEndTurnBtn
    {
        get
        {
            if (My.pos == 1)
            { return endTurnBtn1; }
            else
            { return endTurnBtn2; }
        }
        set
        {
            if (My.pos == 1)
            { endTurnBtn1 = value; }
            else
            { endTurnBtn2 = value; }
        }
    }
    public Button MyShopBtn
    {
        get
        {
            if (My.pos == 1)
            { return shopBtn1; }
            else
            { return shopBtn2; }
        }
        set
        {
            if (My.pos == 1)
            { shopBtn1 = value; }
            else
            { shopBtn2 = value; }
        }
    }
    public Button MyInventBtn
    {
        get
        {
            if (My.pos == 1)
            { return inventBtn1; }
            else
            { return inventBtn2; }
        }
        set
        {
            if (My.pos == 1)
            { inventBtn1 = value; }
            else
            { inventBtn2 = value; }
        }
    }
    public Button OppEndTurnBtn
    {
        get
        {
            if (My.pos == 1)
            { return endTurnBtn2; }
            else
            { return endTurnBtn1; }
        }
        set
        {
            if (My.pos == 1)
            { endTurnBtn2 = value; }
            else
            { endTurnBtn1 = value; }
        }
    }
    public Button OppShopBtn
    {
        get
        {
            if (My.pos == 1)
            { return shopBtn2; }
            else
            { return shopBtn1; }
        }
        set
        {
            if (My.pos == 1)
            { shopBtn2 = value; }
            else
            { shopBtn1 = value; }
        }
    }
    public Button OppInventBtn
    {
        get
        {
            if (My.pos == 1)
            { return inventBtn2; }
            else
            { return inventBtn1; }
        }
        set
        {
            if (My.pos == 1)
            { inventBtn2 = value; }
            else
            { inventBtn1 = value; }
        }
    }
    private Sequence actSeq;
    public static GameObject summonMonObj; //准备召唤的怪兽
    public static MonsterData summonMonData;
    public static BattleMonster selectMonster;
    public static Item selectItem;
    public static Skill skill = Skill.Null;
    public static HomeSkill homeSkill = HomeSkill.Null;
    public static Collider2D targetCollider;
    public static List<Collider2D> targetCols;
    public static Queue<Item> marketQue;//进货物品池
    public static List<Item> shopItems1;
    public static List<Item> shopItems2;
    public static List<Item> MyShopItems//我方商店的物品
    {
        get
        {
            if (My.pos == 1)
            { return shopItems1; }
            else
            { return shopItems2; }
        }
        set
        {
            if (My.pos == 1)
            { shopItems1 = value; }
            else
            { shopItems2 = value; }
        }
    }
    public static List<Item> OppShopItems//敌方商店的物品
    {
        get
        {
            if (My.pos == 1)
            { return shopItems2; }
            else
            { return shopItems1; }
        }
        set
        {
            if (My.pos == 1)
            { shopItems2 = value; }
            else
            { shopItems1 = value; }
        }
    }
    public static List<Item> stocks1;
    public static List<Item> stocks2;
    public static List<Item> MyStocks//我方仓库的物品
    {
        get
        {
            if (My.pos == 1)
            { return stocks1; }
            else
            { return stocks2; }
        }
        set
        {
            if (My.pos == 1)
            { stocks1 = value; }
            else
            { stocks2 = value; }
        }
    }
    public static List<Item> OppStocks//敌方仓库的物品
    {
        get
        {
            if (My.pos == 1)
            { return stocks2; }
            else
            { return stocks1; }
        }
        set
        {
            if (My.pos == 1)
            { stocks2 = value; }
            else
            { stocks1 = value; }
        }
    }
    public static Dictionary<int, MsgBase> sendMsgDic;
    public static Dictionary<int, MsgBase> recMsgDic;
    public static Bubble bubble1;
    public static Bubble bubble2;
    public static Bubble MyBubble
    {
        get
        {
            if (My.pos == 1)
            { return bubble1; }
            else
            { return bubble2; }
        }
        set
        {
            if (My.pos == 1)
            { bubble1 = value; }
            else
            { bubble2 = value; }
        }
    }
    public static Bubble OppBubble
    {
        get
        {
            if (My.pos == 1)
            { return bubble2; }
            else
            { return bubble1; }
        }
        set
        {
            if (My.pos == 1)
            { bubble2 = value; }
            else
            { bubble1 = value; }
        }
    }
    public static Home home1;
    public static Home home2;
    public static Home MyHome
    {
        get
        {
            if (My.pos == 1)
            { return home1; }
            else
            { return home2; }
        }
        set
        {
            if (My.pos == 1)
            { home1 = value; }
            else
            { home2 = value; }
        }
    }
    public static Home OppHome
    {
        get
        {
            if (My.pos == 1)
            { return home2; }
            else
            { return home1; }
        }
        set
        {
            if (My.pos == 1)
            { home2 = value; }
            else
            { home1 = value; }
        }
    }
    public static Bomb bomb;
    public static GroupData gd1;
    public static GroupData gd2;
    public static GroupData MyGD
    {
        get
        {
            if (My.pos == 1)
            { return gd1; }
            else
            { return gd2; }
        }
        set
        {
            if (My.pos == 1)
            { gd1 = value; }
            else
            { gd2 = value; }
        }
    }
    public static GroupData OppGD
    {
        get
        {
            if (My.pos == 1)
            { return gd2; }
            else
            { return gd1; }
        }
        set
        {
            if (My.pos == 1)
            { gd2 = value; }
            else
            { gd1 = value; }
        }
    }
    public static MonsterData asMD1;
    public static MonsterData asMD2;
    public static MonsterData MyAs
    {
        get
        {
            if (My.pos == 1)
            { return asMD1; }
            else
            { return asMD2; }
        }
        set
        {
            if (My.pos == 1)
            { asMD1 = value; }
            else
            { asMD2 = value; }
        }
    }
    public static MonsterData OppAs
    {
        get
        {
            if (My.pos == 1)
            { return asMD2; }
            else
            { return asMD1; }
        }
        set
        {
            if (My.pos == 1)
            { asMD2 = value; }
            else
            { asMD1 = value; }
        }
    }
    public static int buyCount;//购买物品机会
    public static int refreshCount;//刷新物品机会
    public static int useCount;//使用物品机会
    public static int moveCount;
    public static int sumCount;
    public static int turnOwnerPos;//当前回合的玩家位置
    public static bool MyTurn
    {
        get
        {
            if (turnOwnerPos == My.pos)
            { return true; }
            else
            { return false; }
        }
        set
        {
            if (value == true)
            { turnOwnerPos = My.pos; }
            else
            { turnOwnerPos = My.pos == 1 ? 2 : 1; }
        }
    }
    public static bool pause;
    public static int energy1;
    public static int energy2;
    public static int cash1;
    public static int cash2;
    public static int MyEnergy
    {
        get 
        {
            if (My.pos == 1)
            { return energy1; }
            else
            { return energy2; }
        }
        set
        {
            int delta;
            Text myText;
            if (My.pos == 1)
            { 
                delta = value - energy1;
                myText = enerText1;
                energy1 = value;
                if (energy1 < 0)
                { energy1 = 0; }
                myText.text = energy1.ToString();
            }
            else
            {
                delta = value - energy2;
                myText = enerText2;
                energy2 = value;
                if (energy2 < 0)
                { energy2 = 0; }
                myText.text = energy2.ToString();
            }
            if (delta != 0)
            {
                string delStr = delta.ToString();
                if (delta > 0)
                { delStr = "+" + delStr; }
                Vector3 pos = Camera.main.ScreenToWorldPoint(myText.rectTransform.position);
                pos = new Vector3(pos.x, pos.y, 0);
                Color col = new Color32(0,255, 255, 255);
                Display2(delStr, col, pos);
            }
        }
    }
    public static int OppEnergy
    {
        get 
        {
            if (My.pos == 1)
            { return energy2; }
            else
            { return energy1; }
        }
        set
        {
            int delta;
            Text oppText;
            if (My.pos == 1)
            {
                delta = value - energy2;
                oppText = enerText2;
                energy2 = value;
                if (energy2 < 0)
                { energy2 = 0; }
                oppText.text = energy2.ToString();
            }
            else
            {
                delta = value - energy1;
                oppText = enerText1;
                energy1 = value;
                if (energy1 < 0)
                { energy1 = 0; }
                oppText.text = energy1.ToString();
            }
            if (delta != 0)
            {
                string delStr = delta.ToString();
                if (delta > 0)
                { delStr = "+" + delStr; }
                Vector3 pos = Camera.main.ScreenToWorldPoint(oppText.rectTransform.position);
                pos = new Vector3(pos.x, pos.y, 0);
                Color col = new Color32(0, 255, 255, 255);
                Display2(delStr, col, pos);
            }
        }
    }
    public static int MyCash
    {
        get 
        {
            if (My.pos == 1)
            { return cash1; }
            else
            { return cash2; }
        }
        set
        {
            int delta;
            Text myText;
            if (My.pos == 1)
            {
                delta = value - cash1;
                myText = cashText1;
                cash1 = value;
                if (cash1 < 0)
                { cash1 = 0; }
                myText.text = cash1.ToString();
            }
            else
            {
                delta = value - cash2;
                myText = cashText2;
                cash2 = value;
                if (cash2 < 0)
                { cash2 = 0; }
                myText.text = cash2.ToString();
            }
            if (delta != 0)
            {
                string delStr = delta.ToString();
                if (delta > 0)
                { delStr = "+" + delStr; }
                Vector3 pos = Camera.main.ScreenToWorldPoint(myText.rectTransform.position);
                pos = new Vector3(pos.x, pos.y, 0);
                Display2(delStr, Color.yellow, pos);
            }
        }
    }
    public static int OppCash
    {
        get 
        {
            if (My.pos == 1)
            { return cash2; }
            else
            { return cash1; }
        }
        set
        {
            int delta;
            Text oppText;
            if (My.pos == 1)
            {
                delta = value - cash2;
                oppText = cashText2;
                cash2 = value;
                if (cash2 < 0)
                { cash2 = 0; }
                oppText.text = cash2.ToString();
            }
            else
            {
                delta = value - cash1;
                oppText = cashText1;
                cash1 = value;
                if (cash1 < 0)
                { cash1 = 0; }
                oppText.text = cash1.ToString();
            }
            if (delta != 0)
            {
                string delStr = delta.ToString();
                if (delta > 0)
                { delStr = "+" + delStr; }
                Vector3 pos = Camera.main.ScreenToWorldPoint(oppText.rectTransform.position);
                pos = new Vector3(pos.x, pos.y, 0);
                Display2(delStr, Color.yellow, pos);
            }
        }
    }
    public static float chatTime;//上次发送聊天的时间
    public static float effectTime;//上次发送技能的时间
    public static float startTime;//对局开始时的时间
    public static float roundCount;//经过的回合数
    public static int mon2Count1;
    public static int mon2Count2;
    public static int MyMon2Count//我方召唤2级怪的次数
    {
        get
        {
            if (My.pos == 1)
            { return mon2Count1; }
            else
            { return mon2Count2; }
        }
        set
        {
            if (My.pos == 1)
            { mon2Count1 = value; }
            else
            { mon2Count2 = value; }
        }
    }
    public static int OppMon2Count//敌方召唤2级怪的次数
    {
        get
        {
            if (My.pos == 1)
            { return mon2Count2; }
            else
            { return mon2Count1; }
        }
        set
        {
            if (My.pos == 1)
            { mon2Count2 = value; }
            else
            { mon2Count1 = value; }
        }
    }
    public static int dieCount1;
    public static int dieCount2;
    public static int KillCount//杀敌数
    {
        get
        {
            if (My.pos == 1)
            { return dieCount2; }
            else
            { return dieCount1; }
        }
        set
        {
            if (My.pos == 1)
            { dieCount2 = value; }
            else
            { dieCount1 = value; }
        }
    }
    public static int PerishCount//阵亡数
    {
        get
        {
            if (My.pos == 1)
            { return dieCount1; }
            else
            { return dieCount2; }
        }
        set
        {
            if (My.pos == 1)
            { dieCount1 = value; }
            else
            { dieCount2 = value; }
        }
    }
    public static int gameResult;//对局结果
    public static int exTime;//每局游戏中可用的额外时间
    public static int timeOutCount;//超时次数
    public static int sendMsgInd;
    public static int recMsgInd = -100;
    private static int freezPos;//被冻结时间的玩家位置
    public static int FreezPos
    {
        get { return freezPos; }
        set
        {
            freezPos = value;
            if(value>0)
            {
                //冻结特效
            }
            else
            {
                //还原特效
            }
        }
    }
    public static Tape tape;
    public static int dbIndex;//播放到的位置

    void Awake()
    {
        instance = this;
        if (My.ident != Identity.Duelist)
        {
            gameObject.SetActive(false);
            return;
        }
        operPanel.SetActive(false);
        skillPanel.SetActive(false);
        endPanel.SetActive(false);
        homePanel.SetActive(false);
        arrow.transform.position = GameManager.awayScrVec;
        FindBubble();
        FindText();
        FindTimer();
        SetPool();
        InitData();
        SetBtn();
        camps1 = new List<CampMonster>();
        camps2 = new List<CampMonster>();
        targetCols = new List<Collider2D>();
        gridAr = new Grid[9, 9];
        battleMonsters = new List<BattleMonster>();
        stocks1 = new List<Item>();
        stocks2 = new List<Item>();
        SetGrid();
        MyGD = GameManager.groupDic[My.MyGroup];
        OppGD = GameManager.groupDic[My.OppGroup];
        OppAs = GameManager.monDataDic[My.OppAsName];

        MyAs = MyGD.asMon;
        SetCamp();
        SetTape();
    }
    void Start()
    {
        SetHome();
        SetBomb();
        PriorAnim();
        SoundManager.audioBGM.Stop();
        if (My.ident == Identity.Duelist)
        { My.State = PlayState.Duel; }
        if (P2PManager.curLobID != 0)
        { SteamMatchmaking.SetLobbyMemberData((CSteamID)P2PManager.curLobID, "oppID", My.oppID.ToString()); }
        LegacyItem(Item.Null);//要是有想添加的起始物品可以写在这里面，可用于测试
    }
    void Update()
    {
        CheckChatClick();
        if(My.newSpect && MyTurn && Time.time-effectTime>1)
        {
            MsgSitu msgSitu = new MsgSitu();
            msgSitu.situ = new Situation();
            GameManager.SendMsg(msgSitu);
            My.newSpect = false;
        }
        if (Input.GetMouseButtonDown(1))
        {
            RightClick();
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            arrow.transform.position = GameManager.awayScrVec;
        }
        if (summonMonObj != null)//选中阵营里的怪兽准备召唤
        {
            summonMonObj.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 9));
            return;
        }
        if (skill != Skill.Null)
        {
            GameManager.skillDic[skill].Update();
            if (GameManager.skillDic[skill].Check())
            {
                //声明变量来接收关键变量，防止中途被RightClick清掉
                Skill sk1 = skill;
                BattleMonster seMon1 = selectMonster;
                if (sk1 == Skill.Null || seMon1 == null)
                {
                    NetManager.AddPrint("use skill fail");
                    return;
                }
                GameManager.skillDic[sk1].AddCod();
                DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = sk1, skBmCod = new Coord { posX = seMon1.posX, posY = seMon1.posY }, pos = seMon1.ownerPos };
                db.coords = GameManager.skillDic[sk1].coords;
                tape.dbTape.Add(db);
                MsgSkill msgSkill = new MsgSkill { skill = sk1, sourceX = GameManager.skillDic[sk1].selX, sourceY = GameManager.skillDic[sk1].selY };
                msgSkill.coords = GameManager.skillDic[sk1].coords;
                GameManager.SendMsg(msgSkill);
                if (sk1 == Skill.Move)
                { seMon1.MoveCount -= 1; }
                else
                { seMon1.ActCount -= 1; }
                RightClick();
            }
        }
        else if (homeSkill != HomeSkill.Null)
        {
            GameManager.homeSkiDic[homeSkill].Update();
            if (GameManager.homeSkiDic[homeSkill].Check())
            {
                //声明变量来接收关键变量，防止中途被RightClick清掉
                HomeSkill hs1 = homeSkill;
                if (hs1 == HomeSkill.Null)
                {
                    NetManager.AddPrint("use homeSkill fail");
                    return;
                }
                GameManager.homeSkiDic[hs1].AddCod();
                DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = hs1, pos = MyHome.ownerPos };
                db.coords = GameManager.homeSkiDic[hs1].coords;
                tape.dbTape.Add(db);
                MsgHSkill msgHSkill = new MsgHSkill { homeSkill = hs1 };
                msgHSkill.coords = GameManager.homeSkiDic[hs1].coords;
                GameManager.SendMsg(msgHSkill);
                Destroy(HomeSkiBtn.instance.gameObject);
                RightClick();
            }
        }
        else if (selectItem != Item.Null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                targetCollider = SkillBase.GetColl(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            }
            if (targetCollider != null && targetCollider.tag == monsterTag)
            {
                BattleMonster targetMon = targetCollider.GetComponent<BattleMonster>();
                Item seItem = selectItem;
                if (seItem == Item.Null || targetMon == null)
                {
                    NetManager.AddPrint("use item fail");
                    return;
                }
                DuelBehav db = new DuelBehav { behType = BehType.Use, item = seItem, pos = turnOwnerPos };
                db.coords.Add(new Coord { posX = targetMon.posX, posY = targetMon.posY });
                tape.dbTape.Add(db);
                //扣除对应机会
                useCount--;
                //发送Msg
                MsgItUse msgItUse = new MsgItUse { item = seItem, targetX = targetMon.posX, targetY = targetMon.posY };
                GameManager.SendMsg(msgItUse);
                //重设参数
                RightClick();
            }
        }
        if (Time.time - effectTime >= 1 && dbIndex < tape.dbTape.Count)
        {
            RPDManager.AnalyDB2(tape.dbTape[dbIndex]);
            dbIndex++;
            effectTime = Time.time;
        }
    }
    public void RightClick()//如果在执行操作的同时调用，可能会引发线程BUG
    {
        if (summonMonObj != null)//取消召唤
        {
            if (summonMonData.level == 3 || summonMonData == MyAs)//将3级怪或外援的图片归位
            {
                foreach (var camp in MyCamps)
                {
                    if (camp.monsterData == summonMonData)
                    {
                        camp.sprParent.gameObject.SetActive(true);
                        break;
                    }
                }
            }
            else//如果召唤的不是3级怪也不是外援
            {
                foreach (var camp in MyCamps)
                {
                    if (camp.monsterData.level <= 2)
                    { camp.spr.color = new Color(1, 1, 1, 1); }//还原透明度
                }
            }
            Destroy(summonMonObj);
        }
        selectMonster = null;
        skill = Skill.Null;
        homeSkill = HomeSkill.Null;
        targetCollider = null;
        selectItem = Item.Null;
        DisableGrids();
        ResetMonsters();
        operPanel.SetActive(false);
        skillPanel.SetActive(false);
        homePanel.SetActive(false);
        shopPanel.SetActive(false);
        inventPanel.SetActive(false);
        arrow.transform.position = GameManager.awayScrVec;
        GameManager.SetDfCursor();
    }
    public static void ResetMonsters()
    {
        foreach (BattleMonster battleMonster1 in battleMonsters)
        {
            battleMonster1.SetInter(true);
            battleMonster1.frameRen.material = GameManager.instance.sprDefMat;
        }
    }
    public static void DisableGrids()
    {
        foreach (Grid grid in grids)
        {
            grid.SetInter(false);
        }
    }
    public static BattleMonster SearchMonster(int posX, int posY)
    {
        foreach (BattleMonster monster in battleMonsters)
        {
            if (monster.posX == posX && monster.posY == posY)
                return monster;
        }
        return null;
    }
    public static int CheckMonCount(bool myMonsters)
    {
        int count = 0;
        if (myMonsters)//检查我方怪兽（不含基地）数量
        {
            foreach (var bm in battleMonsters)
            {
                if (bm.MyMonster && bm.MonsterData.level > 0)
                    count++;
            }
        }
        else//检查敌方怪兽（不含基地）数量
        {
            foreach (var bm in battleMonsters)
            {
                if (!bm.MyMonster && bm.MonsterData.level > 0)
                    count++;
            }
        }
        return count;
    }
    public static void AddLogText(string str)//牌局
    {
        Tool.SetAutoSizeText(instance.logText, str + "\n" + instance.logText.text);
    }
    public static void SetInfoText(string str)//说明栏
    {
        instance.infoTMP.SetTmpText(str);
    }
    public static void Display1(string text, Color color, Vector3 pos, float speed = 1f, float time = 2f, int size = 50, bool random = false)//提示文字
    {
        GameObject hudOb = hudPool.Get(pos);
        hudOb.transform.rotation = Quaternion.identity;
        hudOb.layer = LayerMask.NameToLayer("HUD");//显示在UI前面
        HUD hud = hudOb.GetComponent<HUD>();
        hud.text = text;
        hud.color = color;
        hud.speed = speed;
        hud.time = time;
        hud.fontSize = size;
        hud.randomDir = random;
        hudPool.Recyc(hudOb, time);
        hud.Scroll2();
    }
    public static void Display2(string text, Color color, Vector3 pos, float speed = 1.3f, float time = 2f, int size = 50)//提示文字新版
    {
        GameObject hudOb = hudPool.Get(pos);
        hudOb.transform.rotation = Quaternion.identity;
        hudOb.layer = LayerMask.NameToLayer("Default");//会被UI遮挡
        HUD hud = hudOb.GetComponent<HUD>();
        hud.text = text;
        hud.color = color;
        hud.speed = speed;
        hud.time = time;
        hud.fontSize = size;
        hudPool.Recyc(hudOb, time);
        hud.Scroll3();
    }
    public static void GameOver(int result, bool delay = true)
    {
        if (gameResult < 100)//防止分出胜负后对面断线
            return;
        gameResult = result;
        if (delay)
        {
            Sequence seq = DOTween.Sequence();
            seq.InsertCallback(1f, GameOver1);
        }
        else
        { GameOver1(); }
    }
    public static void GameOver1()
    {
        if(My.ident == Identity.Spectator)//旁观时
        {
            string expTxt = "";
            if (gameResult == 4)//只在旁观模式出现
            { expTxt = string.Format("投降模板A".Trans(), 2); }
            else if (gameResult == 1)
            {
                if (My.pos == 1)
                { expTxt = string.Format("胜利模板A".Trans(), 1); }
                else
                { expTxt = string.Format("胜利模板A".Trans(), 2); }
            }
            else if (gameResult == 0)
            {
                expTxt = "平局".Trans();
            }
            else if (gameResult == -1)
            {
                if (My.pos == 1)
                { expTxt = string.Format("胜利模板A".Trans(), 2); }
                else
                { expTxt = string.Format("胜利模板A".Trans(), 1); }
            }
            else if (gameResult == -2)
            {
                expTxt = "决斗者离开".Trans();
            }
            else if (gameResult == -4)//只在旁观模式出现
            { expTxt = string.Format("投降模板A".Trans(), 1); }
            GameManager.expPanel1.Warn(expTxt);
            LookManager.GameOver();
            return;
        }
        if (gameResult > 10)
        {
            NetManager.AddPrint("gameResult error");
            return;
        }
        SoundManager.audioBGM.Stop();//停止BGM
        timer1.gameObject.SetActive(false);
        timer2.gameObject.SetActive(false);
        instance.MyEndTurnBtn.gameObject.SetActive(false);
        instance.MyShopBtn.gameObject.SetActive(false);
        instance.MyInventBtn.gameObject.SetActive(false);
        GameObject endPan = instance.endPanel;
        endPan.SetActive(true);
        EndBoard endBoard = endPan.transform.Find("EndBoard").GetComponent<EndBoard>();
        int scChange = Checkout(gameResult);
        endBoard.scChTxt.text = "";
        if (scChange != 0)
        {
            if (scChange>0)
            { endBoard.scChTxt.text = "+"; }
            endBoard.scChTxt.text += scChange.ToString();
        }
        Record.SaveMemo();
        string winTxt = "你赢了".Trans();
        string loseTxt = "你输了".Trans();
        if (My.ident == Identity.Pract || My.ident == Identity.PVE || My.ident == Identity.RePlay)
        {
            winTxt = string.Format("胜利模板A".Trans(), My.pos);
            loseTxt = string.Format("失败模板A".Trans(), My.pos);
        }
        switch (gameResult)
        {
            case 1:
                endBoard.resultText.color = Color.green;
                endBoard.resultText.text = winTxt;
                SoundManager.PlaySE2(SoundManager.instance.winSE);
                break;
            case -1:
                endBoard.resultText.color = Color.black;
                endBoard.resultText.text = loseTxt;
                SoundManager.PlaySE2(SoundManager.instance.loseSE);
                break;
            case 0:
                endBoard.resultText.color = Color.yellow;
                endBoard.resultText.text = "平局".Trans();
                break;
            case -2:
                endBoard.resultText.color = Color.white;
                endBoard.resultText.text = "对手掉线".Trans();
                break;
            default:
                break;
        }
        //修改CountText
        endBoard.killText.text = KillCount.ToString();
        endBoard.perishText.text = PerishCount.ToString();
        endBoard.turnText.text = roundCount.ToString();
        //播放动画
        Sequence seq1 = DOTween.Sequence();
        Vector2 endPos = Camera.main.WorldToScreenPoint(new Vector3(0, 0, 0));
        seq1.Append(endBoard.transform.DOMove(endPos, 1));
        DuelBehav db = new DuelBehav { behType = BehType.DuelEnd, duelResult = gameResult, pos = My.pos };
        tape.dbTape.Add(db);
    }
    public static bool TimeOut()//超时之后的系统判定
    {
        bool surr = false;//是否达到规定次数
        if (My.ident != Identity.Duelist)
            return surr;
        timeOutCount++;
        if(timeOutCount>=3)//如果超时次数达到上限
        {
            MsgCompro msgCompro = new MsgCompro { tie = false };
            GameManager.SendMsg(msgCompro);
            GameOver(-1, delay: false);
            GameManager.expPanel1.Warn("超时投降说明".Trans());
            surr = true;
        }
        else
        {
            string txt = string.Format("超时次数模板A".Trans(), timeOutCount);
            GameManager.expPanel1.Warn(txt);
            surr = false;
        }
        return surr;
    }
    public void CheckChatClick()
    {
        if (My.ident != Identity.Duelist)
            return;
        if (instance.endPanel.activeSelf)
            return;
        if (!Input.anyKeyDown)
            return;
        string str = "";
        foreach (var dChat in GameManager.dChatDic.Values)
        {
            if (dChat.kc == KeyCode.None)
                continue;
            if(Input.GetKeyDown(dChat.kc))
            {
                str = dChat.text;
                break;
            }
        }
        if (str != "")
        { SendChatClick(str); }
    }
    public static bool SendChatClick(string str)
    {
        float interval = 8;
        string warn = "发言间隔过短".Trans();
        if (Time.time - chatTime < interval)//如果距离上次发消息的时间间隔太短
        {
            Display1(warn, Color.black, Vector2.zero);
            return false;
        }
        else
        {
            chatTime = Time.time;
            MyBubble.text.text = str.Trans();
            MsgTalk msgTalk = new MsgTalk { message = str };
            GameManager.SendMsg(msgTalk);
            MyBubble.Show();
            return true;
        }
    }
    public void EndTurnClick()
    {
        StopCoroutine("TurnTimer");
        MyEndTurnBtn.gameObject.SetActive(false);
        MyShopBtn.gameObject.SetActive(false);
        MyInventBtn.gameObject.SetActive(false);
        DuelBehav db = new DuelBehav { behType = BehType.EndTurn,  pos = turnOwnerPos };
        tape.dbTape.Add(db);
    }
    public void TurnRound(int toPos, bool firstTurn)
    {
        bool haveSetBomb = false;//是否已经在遍历bms的过程中对炸弹操作过
        roundCount += 0.5f;
        if (toPos != freezPos && freezPos > 0)
        { FreezPos = 0; }
        if (My.ident != Identity.Spectator && toPos == My.pos)//我方回合
        {
            SoundManager.PlaySE2(SoundManager.instance.myTurnSE);
            if (!My.MyAI)//如果不是AI在操作
            {
                MyEndTurnBtn.gameObject.SetActive(true);
                MyShopBtn.gameObject.SetActive(true);
                MyInventBtn.gameObject.SetActive(true);
            }
            if (My.ident == Identity.Pract || My.ident == Identity.PVE)
            {
                RightClick();
                OppEndTurnBtn.gameObject.SetActive(false);
                OppShopBtn.gameObject.SetActive(false);
                OppInventBtn.gameObject.SetActive(false);
            }
            MyTurn = true;
            moveCount = DuelConfig.maxMoveCount;
            sumCount = DuelConfig.maxSumCount;
            MyEnergy += DuelConfig.turnEnergy;
            buyCount = DuelConfig.maxBuyCount;
            refreshCount = DuelConfig.maxRefCount;
            useCount = DuelConfig.maxUseCount;
            for (int i = battleMonsters.Count - 1; i >= 0; i--)
            {
                if (i > battleMonsters.Count - 1)//在循环过程中battleMonsters.Count可能会变化
                    continue;
                if (battleMonsters[i].Level == -2)
                { haveSetBomb = true; }
                if (battleMonsters[i].MyMonster)
                {
                    battleMonsters[i].ActCount = 1;
                    battleMonsters[i].MoveCount = 1;
                }
                battleMonsters[i].TurnState();//这句话必须放在该循坏的末尾
            }
        }
        else if (My.ident != Identity.Spectator && toPos != My.pos)//对方回合
        {
            RightClick();
            MyTurn = false;
            OppEnergy += DuelConfig.turnEnergy;
            for (int i = battleMonsters.Count - 1; i >= 0; i--)
            {
                if (i > battleMonsters.Count - 1)//在循环过程中battleMonsters.Count可能会变化
                    continue;
                if (battleMonsters[i].Level == -2)
                { haveSetBomb = true; }
                battleMonsters[i].TurnState();//这句话必须放在该循坏的末尾
            }
            if (!firstTurn)
            {
                MsgTurnEnd msgTurnEnd = new MsgTurnEnd { nextPos = toPos };
                GameManager.SendMsg(msgTurnEnd);
            }
        }
        else if (My.ident == Identity.Spectator)
        {
            if(toPos == My.pos)
            {
                MyTurn = true;
                MyEnergy += DuelConfig.turnEnergy;
            }
            else
            {
                MyTurn = false;
                OppEnergy += DuelConfig.turnEnergy;
            }
            for (int i = battleMonsters.Count - 1; i >= 0; i--)
            {
                if (i > battleMonsters.Count - 1)//在循环过程中battleMonsters.Count可能会变化
                    continue;
                if (battleMonsters[i].Level == -2)
                { haveSetBomb = true; }
                battleMonsters[i].TurnState();//这句话必须放在该循坏的末尾
            }
        }
        if (bomb!=null && bomb.sleeping && !firstTurn && !haveSetBomb)//当bomb处于sleeping状态时，需要单独调整状态时间
        {
            bomb.StateCount -= 0.5f;
        }
        for (int i = battleMonsters.Count - 1; i >= 0; i--)
        {
            if (i > battleMonsters.Count - 1)//在循环过程中battleMonsters.Count可能会变化
                continue;
            if (battleMonsters[i].Level > 0)
            {
                battleMonsters[i].turnEffect(battleMonsters[i]);//调用每回合函数
            }
        }
        TurnMark();
        if (My.ident == Identity.PVE && My.MyAI)//单机模式下轮到AI回合
        { 
            PVEDManager.aiStep=0;
        }
        SetTurnText(toPos);//这句放最后防止跳回合BUG
    }
    public void SetTurnText(int pos)
    {
        if (My.ident != Identity.Duelist)
        {
            if (pos == 1)
            {
                timer1.SetTimer(-10);
                timer2.SetTimer(-20);
            }
            else
            {
                timer1.SetTimer(-20);
                timer2.SetTimer(-10);
            }
            return;
        }
        if (My.ident == Identity.Duelist)//如果是决斗者则开始计时
        { StartCoroutine("TurnTimer", pos); }
    }
    public IEnumerator TurnTimer(int pos)
    {
        Timer varyTimer;//行动中玩家的Timer
        Timer staTimer;//等待中玩家的Timer
        if (pos == 1)
        {
            varyTimer = timer1;
            staTimer = timer2;
        }
        else
        {
            varyTimer = timer2;
            staTimer = timer1;
        }
        staTimer.ReTimer("等待".Trans());
        if (My.pos == pos)//轮到我方时开始计时
        {
            if(freezPos==My.pos)//若该回合无法行动则跳过回合
            {
                
            }
            else//可以正常行动，开始计时
            {
                for (int i = DuelConfig.turnTime; i >= 0; i--)//常规时间
                {
                    if (pause)
                    { i++; }
                    varyTimer.SetTimer(i);
                    yield return new WaitForSeconds(1);
                }
                if (exTime > 0)//额外时间
                {
                    for (int j = exTime; j >= 0; j--)
                    {
                        if(pause)
                        {
                            j++;
                        }
                        else
                        {
                            varyTimer.SetTimer(-1, j);
                            exTime--;
                        }
                        yield return new WaitForSeconds(1);
                    }
                }
            }
        }
        else//轮到敌方回合时不显示剩余时间
        { varyTimer.SetTimer(-10); }
        if (My.pos == pos)//如果当前是我方回合，并且时间到
        {
            if (TimeOut() == false)//如果没有因超时而投降
            {
                MyEndTurnBtn.gameObject.SetActive(false);
                MyShopBtn.gameObject.SetActive(false);
                MyInventBtn.gameObject.SetActive(false);
                DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = turnOwnerPos };
                tape.dbTape.Add(db);
            }
        }
    }
    public static void Pause()
    {
        if (instance == null)
            return;
        pause = true;
        instance.endPanel.SetActive(true);
        if (MyTurn)
        {
            instance.MyEndTurnBtn.gameObject.SetActive(false);
            instance.MyShopBtn.gameObject.SetActive(false);
            instance.MyInventBtn.gameObject.SetActive(false);
        }
    }
    public static void Continue()
    {
        if (instance == null)
            return;
        pause = false;
        instance.endPanel.SetActive(false);
        if (MyTurn)
        {
            instance.MyEndTurnBtn.gameObject.SetActive(true);
            instance.MyShopBtn.gameObject.SetActive(true);
            instance.MyInventBtn.gameObject.SetActive(true);
        }
    }
    public void SetBtn()//找到按钮并绑定方法
    {
        Button[] btns = FindObjectsOfType<Button>();
        foreach (var btn in btns)
        {
            switch (btn.name)
            {
                case "EndTurn1":
                    endTurnBtn1 = btn;
                    break;
                case "EndTurn2":
                    endTurnBtn2 = btn;
                    break;
                case "ShopBtn1":
                    shopBtn1 = btn;
                    break;
                case "ShopBtn2":
                    shopBtn2 = btn;
                    break;
                case "InventBtn1":
                    inventBtn1 = btn;
                    break;
                case "InventBtn2":
                    inventBtn2 = btn;
                    break;
                default:
                    break;
            }
        }
        endTurnBtn1.gameObject.SetActive(false);
        endTurnBtn2.gameObject.SetActive(false);
        shopBtn1.gameObject.SetActive(false);
        shopBtn2.gameObject.SetActive(false);
        inventBtn1.gameObject.SetActive(false);
        inventBtn2.gameObject.SetActive(false);
        endTurnBtn1.onClick.AddListener(EndTurnClick);
        endTurnBtn2.onClick.AddListener(EndTurnClick);
    }
    public void SetGrid()//生成格子
    {
        Color col1 = new Color32(255, 255, 255, 255);
        grids = new List<Grid>();
        GameObject parentObj = GameObject.Find("Grids");
        float xPos = Grid.xStart;
        float yPos = Grid.yStart;
        float zPos = 0;
        for (int i = 0; i < 9; i++)
        {
            xPos = Grid.xStart;
            for (int j = 0; j < 9; j++)
            {
                if ((i < 2 || i > 6) && (j < 2 || j > 6))//四个角上不生成格子
                {
                }
                else
                {
                    Grid grid = Instantiate(gridPref).GetComponent<Grid>();
                    grid.transform.position = new Vector3(xPos, yPos, zPos);
                    grid.transform.SetParent(parentObj.transform);
                    grid.xInd = j;
                    grid.yInd = i;
                    grid.spr.color = col1;
                    if(gridSprites.Count>0)
                    {
                        int ind = Random.Range(0, gridSprites.Count);
                        grid.spr.sprite = gridSprites[ind];
                    }
                    grids.Add(grid);
                }
                xPos += Grid.xSpacing;
            }
            yPos += Grid.ySpacing;
        }
        foreach (Grid grid in grids)
        {
            gridAr[grid.xInd, grid.yInd] = grid;
            grid.Disable();
        }
    }
    public void SetHome()
    {
        MonsterData data1 = new MonsterData { level = -1, name = gd1.name, sprite = gd1.sprite, health = gd1.homeHealth };
        MonsterData data2 = new MonsterData { level = -1, name = gd2.name, sprite = gd2.sprite, health = gd2.homeHealth };
        GameObject homeOb1 = Instantiate(homePref, gridAr[Home.posX1, Home.posY1].BMGrPos(), Quaternion.identity);
        GameObject homeOb2 = Instantiate(homePref, gridAr[Home.posX2, Home.posY2].BMGrPos(), Quaternion.identity);
        Home ho1 = homeOb1.GetComponent<Home>();
        Home ho2 = homeOb2.GetComponent<Home>();
        ho1.posX = Home.posX1;
        ho1.posY = Home.posY1;
        ho2.posX = Home.posX2;
        ho2.posY = Home.posY2;
        ho1.ownerPos = 1;
        ho1.MonsterData = data1;
        home1 = ho1;
        ho2.ownerPos = 2;
        ho2.MonsterData = data2;
        home2 = ho2;
        SpriteRenderer homeSprRen1 = homeOb1.transform.Find("sprite").GetComponent<SpriteRenderer>();
        SpriteRenderer homeSprRen2 = homeOb2.transform.Find("sprite").GetComponent<SpriteRenderer>();
        ho1.MaxHP += DuelConfig.exHomeHP;
        ho2.MaxHP += DuelConfig.exHomeHP;
        ho1.SyncHP(ho1.MaxHP);
        ho2.SyncHP(ho2.MaxHP);
        ho1.SetInter(true);
        ho2.SetInter(true);
        float sizeX = 1.1f;
        float sizeY = 1.1f;
        float xSca1 = sizeX / (homeSprRen1.bounds.size.x / homeSprRen1.transform.localScale.x);
        float ySca1 = sizeY / (homeSprRen1.bounds.size.y / homeSprRen1.transform.localScale.y);
        homeSprRen1.transform.localScale = new Vector2(xSca1, ySca1);
        float xSca2 = sizeX / (homeSprRen2.bounds.size.x / homeSprRen2.transform.localScale.x);
        float ySca2 = sizeY / (homeSprRen2.bounds.size.y / homeSprRen2.transform.localScale.y);
        homeSprRen2.transform.localScale = new Vector2(xSca2, ySca2);
        battleMonsters.Add(ho1);
        battleMonsters.Add(ho2);
        gridAr[Home.posX1, Home.posY1].existMonster = true;
        gridAr[Home.posX2, Home.posY2].existMonster = true;
    }
    public void SetBomb()
    {
        if (!DuelConfig.useBomb)
            return;
        MonsterData data = new MonsterData { level = -2, name = "定时炸弹", health = Bomb.maxHealth };
        GameObject bombObj = Instantiate(bombPref, gridAr[Bomb.x, Bomb.y].BMGrPos(), Quaternion.identity);
        Bomb bomb1 = bombObj.GetComponent<Bomb>();
        bomb1.posX = Bomb.x;
        bomb1.posY = Bomb.y;
        bomb1.ownerPos = 0;
        bomb1.MonsterData = data;
        bomb1.Sleep();
        bomb = bomb1;
        gridAr[Bomb.x,Bomb.y].existMonster = true;
    }
    public void FindBubble()
    {
        Bubble[] bubbles = FindObjectsOfType<Bubble>();
        foreach (var bu in bubbles)
        {
            if (bu.name == "BubbleL")
                bubble1 = bu;
            else if (bu.name == "BubbleR")
                bubble2 = bu;
        }
    }
    public void FindText()//获取能量文本和计时器文本的引用
    {
        Text[] texts = FindObjectsOfType<Text>();
        foreach (var text in texts)
        {
            switch (text.name)
            {
                case "Ener1":
                    enerText1 = text;
                    break;
                case "Ener2":
                    enerText2 = text;
                    break;
                case "Cash1":
                    cashText1 = text;
                    break;
                case "Cash2":
                    cashText2 = text;
                    break;
                default:
                    break;
            }
        }
    }
    public void FindTimer()
    {
        timer1 = GameObject.Find("Timer1").GetComponent<Timer>();
        timer2 = GameObject.Find("Timer2").GetComponent<Timer>();
    }
    public void SetCamp()
    {
        float posY = CampMonster.posY;//第一个camp的高度
        float ySpacing = CampMonster.ySpacing;
        float sizeX = CampMonster.sizeX;//图片大小
        float sizeY = CampMonster.sizeY;
        float sizeX2 = CampMonster.sizeX2;//外援图片大小
        float sizeY2 = CampMonster.sizeY2;
        foreach (GroupData groupData in GameManager.instance.groupList.groups)
        {
            if (groupData.group == My.group1)
            {
                float y = posY;
                foreach (MonsterData monsterData in groupData.monsters)
                {
                    GameObject gameObject = Instantiate(campMonPref);
                    CampMonster campMonster = gameObject.GetComponent<CampMonster>();
                    campMonster.ownerPos = 1;
                    campMonster.monsterData = monsterData;
                    SpriteRenderer spriteRenderer = campMonster.spr;
                    spriteRenderer.sprite = monsterData.sprite;
                    gameObject.transform.position = new Vector2(CampMonster.posX01, y);
                    float xScaM = 4 / spriteRenderer.sprite.bounds.size.x;
                    float yScaM = 4 / spriteRenderer.sprite.bounds.size.y;
                    spriteRenderer.transform.localScale = new Vector2(xScaM, yScaM);//在整体缩放之前需先对怪兽图单独缩放
                    //自动缩放
                    float xSca = sizeX / spriteRenderer.bounds.size.x;
                    float ySca = sizeY / spriteRenderer.bounds.size.y;
                    campMonster.sprParent.localScale = new Vector2(xSca, ySca);//整体缩放

                    if (monsterData.level == 3)
                    { campMonster.lockSpr.gameObject.SetActive(true); }
                    camps1.Add(campMonster);
                    y -= ySpacing;
                }
                //设置我方外援
                GameObject gameObject2 = Instantiate(campAsPref);
                CampAsMon campAs = gameObject2.GetComponent<CampAsMon>();
                campAs.ownerPos = 1;
                campAs.monsterData = asMD1;
                SpriteRenderer spriteRenderer2 = campAs.spr;
                gameObject2.transform.position = new Vector2(CampMonster.posX01, y);
                //自动缩放
                float xSca2 = sizeX2 / spriteRenderer2.bounds.size.x;
                float ySca2 = sizeY2 / spriteRenderer2.bounds.size.y;
                campAs.sprParent.localScale = new Vector2(xSca2, ySca2);
                camps1.Add(campAs);
            }
            if (groupData.group == My.group2)
            {
                float y = posY;
                foreach (MonsterData monsterData in groupData.monsters)
                {
                    GameObject gameObject = Instantiate(campMonPref);
                    CampMonster campMonster = gameObject.GetComponent<CampMonster>();
                    campMonster.ownerPos = 2;
                    campMonster.monsterData = monsterData;
                    SpriteRenderer spriteRenderer = campMonster.spr;
                    spriteRenderer.sprite = monsterData.sprite;
                    gameObject.transform.position = new Vector2(CampMonster.posX02, y);
                    float xScaM = 4 / spriteRenderer.sprite.bounds.size.x;
                    float yScaM = 4 / spriteRenderer.sprite.bounds.size.y;
                    spriteRenderer.transform.localScale = new Vector2(xScaM, yScaM);//在整体缩放之前需先对怪兽图单独缩放
                    //自动缩放
                    float xSca = sizeX / spriteRenderer.bounds.size.x;
                    float ySca = sizeY / spriteRenderer.bounds.size.y;
                    campMonster.sprParent.localScale = new Vector2(xSca, ySca);

                    if (monsterData.level == 3)
                    { campMonster.lockSpr.gameObject.SetActive(true); }
                    camps2.Add(campMonster);
                    y -= ySpacing;
                }
                //设置敌方外援。由于对手的默认外援和我方设置的不一样，所以不能直接读取groupData.asMon
                GameObject gameObject2 = Instantiate(campAsPref);
                CampAsMon campAs = gameObject2.GetComponent<CampAsMon>();
                campAs.ownerPos = 2;
                campAs.monsterData = asMD2;
                SpriteRenderer spriteRenderer2 = campAs.spr;
                gameObject2.transform.position = new Vector2(CampMonster.posX02, y);
                //自动缩放
                float xSca2 = sizeX2 / spriteRenderer2.bounds.size.x;
                float ySca2 = sizeY2 / spriteRenderer2.bounds.size.y;
                campAs.sprParent.localScale = new Vector2(xSca2, ySca2);
                camps2.Add(campAs);
            }
        }
    }
    public void SetDuelConfig()
    {
        //根据对局前的设置来初始化DuelConfig里的数据
    }
    public void SetPool()//找到并设置对象池
    {
        hudPool = GameObject.Find("HUDPool").GetComponent<ObjectPool>();
        atPool = GameObject.Find("ATPool").GetComponent<ObjectPool>();
        getAnimPool= GameObject.Find("GetAnimPool").GetComponent<ObjectPool>();
        skillCellPool = GameObject.Find("SkillCellPool").GetComponent<ObjectPool>();
        ObjectPool.Handle1 getAct = (obj) => { obj.transform.SetParent(instance.skillPanel.transform); };
        ObjectPool.Handle1 recAct = (obj) => { obj.transform.SetParent(null); };
        hudPool.InitPool(hudPref, 4);
        atPool.InitPool(actTextPref, 3);
        getAnimPool.InitPool(getAnimPref, 2);
        skillCellPool.InitPool(skillCellPref, 6, getAct, recAct);
    }
    public void InitData()//初始化相关数据
    {
        moveCount = 0;
        sumCount = 0;
        energy1 = 0;
        energy2 = 0;
        cash1 = 0;
        cash2 = 0;
        chatTime = 0;
        effectTime = 0;
        startTime = Time.time;
        roundCount = 0;
        mon2Count1 = 0;
        mon2Count2 = 0;
        dieCount1 = 0;
        dieCount2 = 0;
        gameResult = 100;
        timeOutCount = 0;
        dbIndex = 0;
        exTime = DuelConfig.maxExTime;
        InitEnergy();
        InitCash();
        InitMsgDic();
        logText.text = "";
        turnOwnerPos = 0;
        freezPos = 0;
        pause = false;
        tape = new Tape();
    }
    public static void InitEnergy()
    {
        int myBeginEnergy;
        int oppBeginEnergy;
        if (My.firstPosition != My.pos)//后手多1个能量
        {
            myBeginEnergy = DuelConfig.startEnergy + 1;
            oppBeginEnergy = DuelConfig.startEnergy;
        }
        else
        {
            oppBeginEnergy = DuelConfig.startEnergy + 1;
            myBeginEnergy = DuelConfig.startEnergy;
        }
        MyEnergy = myBeginEnergy;
        OppEnergy = oppBeginEnergy;
    }
    public static void InitCash()
    {
        int myBeginCash = DuelConfig.startCash;
        int rivBeginCash = DuelConfig.startCash;
        MyCash = myBeginCash;
        OppCash = rivBeginCash;
    }
    public static void InitMsgDic()
    {
        if (P2PManager.curLobID == 0)//只在steam联机时用到该机制
            return;
        recMsgInd = -100;//预初始化
        recMsgDic = new Dictionary<int, MsgBase>();
        if (sendMsgDic == null)//第1次使用
        {
            sendMsgDic = new Dictionary<int, MsgBase>();
            sendMsgInd = 1;
            return;
        }
        if (!sendMsgDic.ContainsKey(1))//若1-10000这个区间没有被占用
        {
            List<int> removeKeys = sendMsgDic.Keys.Where(key => key >= 1 && key <= 20000).ToList();//将当前区间及太老的区间重置
            foreach (var key in removeKeys)
            {
                sendMsgDic.Remove(key);
            }
            sendMsgInd = 1;
        }
        else if (!sendMsgDic.ContainsKey(10001))//若10001-20000这个区间没有被占用
        {
            List<int> removeKeys = sendMsgDic.Keys.Where(key => key >= 10001).ToList();
            foreach (var key in removeKeys)
            {
                sendMsgDic.Remove(key);
            }
            sendMsgInd = 10001;
        }
        else//若前两个区间都被占用，就用20000以后的这个区间
        {
            List<int> removeKeys = sendMsgDic.Keys.Where(key => key >= 20001 || (key >= 1 && key <= 10000)).ToList();
            foreach (var key in removeKeys)
            {
                sendMsgDic.Remove(key);
            }
            sendMsgInd = 20001;
        }
    }
    public static GameObject PlayFAnim(GameObject animPref, Vector3 position)
    {
        if (animPref == null)
            return null;
        GameObject animObj = Instantiate(animPref);
        animObj.transform.position = new Vector3(position.x, position.y, -7);
        return animObj;
    }
    public void PriorAnim()
    {
        GameManager.tipMark.gameObject.SetActive(true);
        GameManager.tipMark.transform.localScale = new Vector2(1, 1);
        GameManager.tipMark.rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 400);
        GameManager.tipMark.rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 100);
        GameManager.tipMark.ima.color = new Color(1, 1, 1, 1);
        GameManager.tipMark.transform.position= Camera.main.WorldToScreenPoint(Vector2.zero);
        if (My.ident == Identity.Duelist)
        {
            if (My.firstPosition == My.pos)
            { GameManager.tipMark.text.text = "我方先手"; }
            else
            { GameManager.tipMark.text.text = "对方先手"; }
        }
        else
        {
            if (My.firstPosition == 1)
            { GameManager.tipMark.text.text = "玩家1先手"; }
            else
            { GameManager.tipMark.text.text = "玩家2先手"; }
        }
        GameManager.tipMark.text.text = GameManager.tipMark.text.text.Trans();
        GameManager.tipMarkSeq.Kill();//防止之前残留动画影响
        GameManager.tipMarkSeq = DOTween.Sequence();
        GameManager.tipMarkSeq.InsertCallback(2f, SeqCall1);
        TweenCallback tc2 = () => { SoundManager.PlaySE(SoundManager.instance.cardSE); };
        float time1 = 0.1f;
        float time2 = 0.1f;
        foreach (var cm in camps1)
        {
            GameManager.tipMarkSeq.Insert(time1, cm.transform.DOMoveX(CampMonster.posX1, 0.3f));
            GameManager.tipMarkSeq.InsertCallback(time1, tc2);
            time1 += 0.2f;
        }
        foreach (var cm in camps2)
        {
            GameManager.tipMarkSeq.Insert(time2, cm.transform.DOMoveX(CampMonster.posX2, 0.3f));
            GameManager.tipMarkSeq.InsertCallback(time2, tc2);
            time2 += 0.2f;
        }
    }
    public void TurnMark()
    {
        GameManager.tipMark.gameObject.SetActive(true);
        GameManager.tipMark.transform.localScale = new Vector2(1, 1);
        GameManager.tipMark.rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 300);
        GameManager.tipMark.rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 100);
        GameManager.tipMark.ima.color = new Color(1, 1, 1, 1);
        Vector2 start;
        Vector2 mid = Camera.main.WorldToScreenPoint(Vector2.zero);
        Vector2 end;
        if (turnOwnerPos == 1)
        { 
            start = Camera.main.WorldToScreenPoint(new Vector2(50, 0));
            end = Camera.main.WorldToScreenPoint(new Vector2(-50, 0));
        }
        else
        {
            start = Camera.main.WorldToScreenPoint(new Vector2(-50, 0));
            end = Camera.main.WorldToScreenPoint(new Vector2(50, 0));
        }
        if (My.ident==Identity.Duelist)
        {
            if(MyTurn)
            { GameManager.tipMark.text.text = "我方回合"; }
            else
            { GameManager.tipMark.text.text = "对手回合"; }
        }
        else
        {
            if(turnOwnerPos==1)
            { GameManager.tipMark.text.text = "玩家1回合"; }
            else
            { GameManager.tipMark.text.text = "玩家2回合"; }
        }
        GameManager.tipMark.text.text = GameManager.tipMark.text.text.Trans();
        GameManager.tipMark.transform.position = start;
        GameManager.tipMarkSeq.Kill();
        GameManager.tipMarkSeq = DOTween.Sequence();
        GameManager.tipMarkSeq.Append(GameManager.tipMark.transform.DOMove(mid, 0.2f).SetEase(Ease.Linear));
        GameManager.tipMarkSeq.AppendInterval(1f);
        GameManager.tipMarkSeq.Append(GameManager.tipMark.transform.DOMove(end, 0.5f).SetEase(Ease.Linear));
    }
    public void ActMark(BattleMonster actMon, Skill skill, string str)//怪兽行动时，显示具体的行动名
    {
        if (skill == Skill.Attack || skill == Skill.Move)
            return;
        ActText actText = atPool.Get().GetComponent<ActText>();
        int z = -5;
        switch (skill)//根据技能类型决定字体颜色
        {
            case Skill.Null:
                actText.mesh.material.color = Color.white;
                break;
            case Skill.BornSki:
                actText.mesh.material.color = Color.red;
                break;
            case Skill.DeSki:
                actText.mesh.material.color = Color.black;
                break;
            default:
                actText.mesh.material.color = Color.magenta;
                break;
        }
        //更改文字、缩放、移动、放大、等待、移走
        actText.teMesh.text = str.Trans();
        actSeq = DOTween.Sequence();
        Vector3 sScale = new Vector3(0.1f, 0.1f, 1f);
        Vector3 nScale = new Vector3(1f, 1f, 1f);
        actText.transform.localScale = sScale;
        if (skill == Skill.BornSki)//如果是战吼，就显示在召唤格子处。因为怪兽出现的位置会变化
        {
            Vector3 gridPosition = gridAr[actMon.posX, actMon.posY].transform.position;
            actText.transform.position = new Vector3(gridPosition.x, gridPosition.y, z);
        }
        else
        { actText.transform.position = new Vector3(actMon.transform.position.x, actMon.transform.position.y, z); }
        actSeq.Append(actText.transform.DOScale(nScale, 0.7f));
        actSeq.AppendInterval(2.5f);
        actSeq.AppendCallback(actText.SeqCall);
    }
    public void SeqCall1()
    {
        GameManager.tipMark.gameObject.SetActive(false);
        timer1.gameObject.SetActive(true);
        timer2.gameObject.SetActive(true);
        TurnRound(My.firstPosition, true);
        int num = Random.Range(0,3);
        if (num == 0)
        { SoundManager.PlayBGM(SoundManager.instance.bgmDuel); }
        else if(num==1)//播放1号位阵营BGM
        { SoundManager.PlayBGM(GameManager.grBgmDic[My.group1]); }
        else if (num == 2)//播放2号位阵营BGM
        { SoundManager.PlayBGM(GameManager.grBgmDic[My.group2]); }
    }
    public static int IndexWork(int num)//让序列更符合玩家的阅读习惯
    {
        return num + 1;
    }
    public static void GetItem(bool IsMy,Item newIt)
    {
        if (newIt == Item.Null)
            return;
        float animTime = 0.7f;
        if(IsMy)//我方仓库新增物品
        {
            MyStocks.Add(newIt);
            ItemAnim(newIt, animTime, MyHome);
        }
        else//敌方仓库新增物品
        {
            OppStocks.Add(newIt);
            ItemAnim(newIt, animTime, OppHome);
        }
        SoundManager.PlaySE(SoundManager.instance.getSE);
    }
    public static void LegacyItem(Item newIt)//添加起始物品
    {
        GetItem(true, newIt);
        GetItem(false, newIt);
    }
    public static void SetEnergy(int value,bool IsMy)//只设置数值，不会触发特效。旁观用
    {
        if(IsMy)
        {
            MyEnergy = value;
            if (MyEnergy < 0)
            { MyEnergy = 0; }
            MyEnerText.text = MyEnergy.ToString();
        }
        else
        {
            OppEnergy = value;
            if (OppEnergy < 0)
            { OppEnergy = 0; }
            OppEnerText.text = OppEnergy.ToString();
        }
    }
    public static void SetCash(int value, bool IsMy)//只设置数值，不会触发特效。旁观用
    {
        if (IsMy)
        {
            MyCash = value;
            if (MyCash < 0)
            { MyCash = 0; }
            MyCashText.text = MyCash.ToString();
        }
        else
        {
            OppCash = value;
            if (OppCash < 0)
            { OppCash = 0; }
            OppCashText.text = OppCash.ToString();
        }
    }
    public static int Checkout(int res)//游戏结束之后结算分数
    {
        int change = 0;//分数变化
        if (My.oppID == 0 || My.oppScore < 0)//根本没与其他玩家对战
            return change;
        //以后如果新增rank匹配，结算规则需要更改
        if (res == 0)//平局
            return change;
        else if (res == -10)//我方掉线
        { change = -1; }
        else if (res == -2)//敌方掉线
        { change = 1; }
        else
        {
            int differ = My.oppScore - My.Score;
            int mult = differ / 100;//敌我分数的阶级差
            if (res == 1)//赢
            {
                My.winTime++;
                My.WinStreak++;
                change = 10 + mult * 2;
                if (change <= 0)
                { change = 1; }//最少+1分
            }
            else if (res == -1)//输
            {
                My.loseTime++;
                My.WinStreak = 0;//终结连胜
                change = -10 + mult * 2;
                if (change >= 0)
                { change = -1; }//最少-1分
            }
            else if (res == 0)
            {
                My.WinStreak = 0;//终结连胜
            }
        }
        if (My.duelMode != DuelMode.Rank)
        { My.Score += change; }
        else
        {
            //单独增加rank分
        }
        Record.SaveRec();//存档
        return change;
    }
    public static void SetTape()//将对战信息同步至tape中
    {
        tape.dbTape = new List<DuelBehav>();
        tape.shopItems1 = Tool.DuplicateList(shopItems1);
        tape.shopItems2 = Tool.DuplicateList(shopItems2);
        tape.marketQue = new Queue<Item>(marketQue);
        tape.firstPos = My.firstPosition;
        tape.group1 = My.group1;
        tape.group2 = My.group2;
        tape.asName1 = My.asName1;
        tape.asName2 = My.asName2;
        tape.homeSki1 = My.homeSki1;
        tape.homeSki2 = My.homeSki2;
        tape.ener = DuelConfig.startEnergy;
        tape.cash = DuelConfig.startCash;
        tape.exHP = DuelConfig.exHomeHP;
        tape.version = GameManager.version;
        tape.name1 = "p1";
        tape.name2 = "p2";
        if (My.ident != Identity.Duelist)
        { return; }
        if (My.pos == 1)
        {
            tape.name1 = My.name;
            tape.name2 = My.OppName;
        }
        else
        {
            tape.name1 = My.OppName;
            tape.name2 = My.name;
        }
    }
    public static bool SaveTape(string tapeName)
    {
        bool succ = false;//是否保存成功
        string fileName = tapeName + ".dtp";
        string folder = Application.dataPath;
        string path = folder + "/" + fileName;
        if (tape==null)
        { NetManager.AddPrint("errorST1"); return succ; }
        if (!Directory.Exists(folder))
        { NetManager.AddPrint("errorST2"); return succ; }
        string jsonS = JsonConvert.SerializeObject(tape);
        StreamWriter sw = new StreamWriter(path);
        sw.Write(jsonS);
        sw.Close();
        succ = true;
        return succ;
    }
    public static void ItemAnim(Item newIt, float animTime,BattleMonster bm)
    {
        Vector3 pos = new Vector3(bm.transform.position.x, bm.transform.position.y + 2,0);
        GameObject sprOb = getAnimPool.Get(pos);
        getAnimPool.Recyc(sprOb, animTime);
        SpriteRenderer sprRen = sprOb.GetComponent<SpriteRenderer>();
        sprRen.sprite = GameManager.itemSprDic[newIt].sprU;
        sprRen.color = new Color(1, 1, 1, 0.5f);
        Tool.ChangeSprSize(sprRen, 1.1f, 1.1f);
        sprOb.transform.DOMove(bm.transform.position, animTime).SetEase(Ease.Linear);
    }
    public static void StateAnim(State state, float animTime, BattleMonster bm)
    {
        Vector3 pos = new Vector3(bm.transform.position.x, bm.transform.position.y + 0.5f, 0);
        GameObject sprOb = getAnimPool.Get(pos);
        getAnimPool.Recyc(sprOb, animTime);
        SpriteRenderer sprRen = sprOb.GetComponent<SpriteRenderer>();
        sprRen.sprite = GameManager.stateSprDic[state];
        sprRen.color = new Color(1, 1, 1, 1f);
        float sizeX = 1f;
        float sizeY = 1f;
        float xSca = sizeX / (sprRen.bounds.size.x / sprRen.transform.localScale.x);
        float ySca = sizeY / (sprRen.bounds.size.y / sprRen.transform.localScale.y);
        float toXSc= 0.1f / (sprRen.bounds.size.x / sprRen.transform.localScale.x);
        float toYSc = 0.1f / (sprRen.bounds.size.y / sprRen.transform.localScale.y);
        sprRen.transform.localScale = new Vector2(xSca, ySca);
        sprOb.transform.DOScale(new Vector2(toXSc,toYSc), animTime).SetEase(Ease.Linear);
    }
    public static int DieCash(MonsterData md)
    {
        int cash = 0;
        if(md.level<=0)
        { return cash; }
        if(md.level<=2)
        {
            cash = 3 * md.level;
        }
        else
        {
            cash = 6 + (md.level - 2) * 4;
        }
        return cash;
    }
    public static int DieEner(MonsterData md)
    {
        int ener = 0;
        return ener;
    }
}
