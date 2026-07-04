using DG.Tweening;
using LitJson;
using Pixeye.Unity;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour//此脚本挂在GameManager上
{
    public static GameManager instance;
    public const float version = 0.961f;
    public static float refTime = 0;//上次刷新的时间
    public static Vector3 awayScrVec;//让物体在屏幕中看不见的坐标
    public static List<string> lastSceNames;//最后所处的场景
    public static GameObject canvas2;
    public static AskPan askPanel;//用于询问的通用Panel
    public static ExpPan expPanel1;//用于说明的通用Panel
    public static ExpPan expPanel2;//备用的通用Panel
    public static GameObject sifPanel;//系统消息及按钮
    public static WaitPan waitPan;//等待窗口，需要时再创建
    public static GameObject waitPanPref;
    public static Hover hover;//悬停说明框
    public static TipMark tipMark;//短暂提示效果
    public static Sequence tipMarkSeq;
    public static GameObject systemInfo;
    public static Text netText;//系统消息
    public static Button sysInfoBtn;
    public static bool isServerSec = false;
    public static bool isClientSec = false;
    private static Coroutine reconCoroutine;
    public GroupList groupList;
    public TutItemList tutList;
    public GameObject helpPan;//百科全书
    [Foldout("BaseEffect", true)] public GameObject recovAnimPref;//回血动画
    public GameObject recovAnimPref2;
    public GameObject clearAnimPref;//清除状态动画
    public GameObject skillAnimPref;//技能动画
    public GameObject deadAnimPref;//阵亡动画
    [Foldout("BaseEffect", false)] public GameObject deadAnimHPref;//基地破坏动画
    [Foldout("SkillEffect", true)] public Sprite killSpr;
    public Sprite getArrowSpr;
    public Sprite cashSpr;
    public ParticleSystem hardHitEff;//重击动画
    public ParticleSystem superHitEff;
    public ParticleSystem desHardHitEff;
    public ParticleSystem strikeWeakEff;
    public ParticleSystem huntGiantEff;
    public ParticleSystem combHitEff;
    public ParticleSystem demolitionEff;
    public ParticleSystem judgeEff;
    public ParticleSystem suckEff;
    public ParticleSystem suppressEff;
    public ParticleSystem lineAttackEff;
    public ParticleSystem stabEff;
    public ParticleSystem auLaserEff;
    public ParticleSystem crossEff;
    public ParticleSystem circleSlashEff;
    public ParticleSystem circleCombatEff;
    public ParticleSystem explodeEff;
    public ParticleSystem shootEff;//射击动画
    public ParticleSystem snipeEff;
    public ParticleSystem desShootEff;
    public ParticleSystem magicArrowEff;
    public ParticleSystem implosionEff;
    public ParticleSystem ruinCityEff;
    public ParticleSystem cannonEff;
    public ParticleSystem deathInformEff;
    public ParticleSystem fireRainEff;
    public ParticleSystem armageddonEff;
    public ParticleSystem doomShineEff;
    public ParticleSystem stateAttackEff;
    public ParticleSystem cheerEff;
    public ParticleSystem temptEff;
    public ParticleSystem attractEff;
    public ParticleSystem repulsionEff;
    public ParticleSystem contributeEff;
    public ParticleSystem absorbEff;
    public ParticleSystem arcaneAbsorbEff;
    public ParticleSystem fusionEff;
    public ParticleSystem evocateIEff;
    public ParticleSystem evocateIIEff;
    public ParticleSystem evocateIIIEff;
    [Foldout("SkillEffect", false)] public ParticleSystem doomRitualEff;
    [Foldout("Cursor", true)] public Texture2D cursor1;
    [Foldout("Cursor", false)] public SpCursor spCursor;
    [Space()]
    public Material sprDefMat;//图片默认材质
    public Material outLineMat1;//外发光材质
    [Space()]
    public Sprite emptySprite;
    public Sprite defStSprite;//处于默认状态时的PalyerBar图标
    public Sprite duelStSprite;//处于决斗状态时的PalyerBar图标
    public Sprite lookStSprite;
    [Space()]
    public List<HSSprite> hsSprites;
    public static List<DuelHistory> dhList;
    public static Dictionary<Group, AudioClip> grBgmDic;//阵营对应的BGM
    public static Dictionary<BtnType, AudioClip> btnSvDic;//Btn种类对应的SE
    public static Dictionary<string, MonsterData> monDataDic;
    public static Dictionary<string, bool> monCollDic;//该怪兽是否在Gallery解锁
    public static Dictionary<Item, bool> combNoteDic;//该合成道具是否在笔记里解锁
    public static Dictionary<HomeSkill, HomeSkiBase> homeSkiDic;
    public static Dictionary<AutoEffect, PassiveBase> autoEffDic;
    public static Dictionary<Skill, SkillBase> skillDic;
    public static Dictionary<State, StateBase> stateDic;
    public static Dictionary<Item, ItemBase> itemDic;
    public static Dictionary<EdItem, EdItemBase> edItemDic;
    public static Dictionary<Group, GroupData> groupDic;
    public static Dictionary<State, Sprite> stateSprDic;
    public static Dictionary<Item, ItemSpr> itemSprDic;
    public static Dictionary<Skill, Sprite> skillSprDic;
    public static Dictionary<EdItem, Sprite> edItemSprDic;
    public static Dictionary<Tutorial, Dictionary<int, TutorItem[]>> tutorDic;//教程枚举及内容,int代表页数
    public static Dictionary<int, DChat> dChatDic;


    private void Awake()
    {
        instance = this;
        awayScrVec = new Vector3(15, 1, 0);
        SteamAPI.Init();
        GameObject gameManager = GameObject.Find("GameManager");
        GameObject langManager = GameObject.Find("LangManager");
        canvas2 = GameObject.Find("Canvas2");
        askPanel = GameObject.Find("AskPan").GetComponent<AskPan>();
        expPanel1 = GameObject.Find("ExpPan").GetComponent<ExpPan>();
        expPanel2 = GameObject.Find("ExpPan2").GetComponent<ExpPan>();
        sifPanel = GameObject.Find("SIFPan");
        systemInfo = GameObject.Find("SysInfo");
        netText = GameObject.Find("SysInfo/Display/NetText").GetComponent<Text>();
        sysInfoBtn = GameObject.Find("SysInfoSwitch").GetComponent<Button>();
        hover = GameObject.Find("Hover").GetComponent<Hover>();
        tipMark= GameObject.Find("TipMark").GetComponent<TipMark>();
        waitPanPref = Resources.Load<GameObject>("Prefabs/WaitPan");
        DontDestroyOnLoad(gameManager);
        DontDestroyOnLoad(langManager);
        DontDestroyOnLoad(canvas2);
        sysInfoBtn.onClick.AddListener(OnSysInfoBtnClick);
        expPanel1.gameObject.SetActive(false);
        expPanel2.gameObject.SetActive(false);
        askPanel.gameObject.SetActive(false);
        sifPanel.SetActive(false);
        hover.gameObject.SetActive(false);
        lastSceNames = new List<string>();
        Record.LoadDuelHistories();
        SceneManager.sceneLoaded += OnSceLoaded;
        SetDfCursor();


        InitDic();
        LoadConfig();
        Record.LoadRec();
    }
    private void Start()
    {
        InitClass();
        Record.LoadCombNote();//这个必须放在InitClass后面
        SceneManager.LoadScene("MainMenu");
        ServerManager.AddEventListener(NetEvent.ListenSuccess, SOnListenSuccess);
        ServerManager.AddEventListener(NetEvent.NewClient, SOnNewClient);
        ServerManager.AddEventListener(NetEvent.ClientClose, SOnClientClose);
        ServerManager.AddEventListener(NetEvent.ServerClose, SOnServerClose);
        ServerManager.AddEventListener(NetEvent.Timer, SOnTimer);
        ServerManager.AddMsgListener("MsgChat", SOnMsgChat);
        ServerManager.AddMsgListener("MsgPing", SOnMsgPing);
        ServerManager.AddMsgListener("MsgLook", SOnMsgLook);
        ServerManager.AddMsgListener("MsgSitu", SOnMsgSitu);
        ServerManager.AddMsgListener("MsgJoin", SOnMsgJoin);
        ServerManager.AddMsgListener("MsgDuel", SOnMsgDuel);
        ServerManager.AddMsgListener("MsgSummon", SOnMsgSummon);
        ServerManager.AddMsgListener("MsgSkill", SOnMsgSkill);
        ServerManager.AddMsgListener("MsgTurnEnd", SOnMsgTurnEnd);
        ServerManager.AddMsgListener("MsgTalk", SOnMsgTalk);
        ServerManager.AddMsgListener("MsgCompro", SOnMsgCompro);
        ServerManager.AddMsgListener("MsgPlayer", SOnMsgPlayer);
        ServerManager.AddMsgListener("MsgState", SOnMsgState);
        ServerManager.AddMsgListener("MsgHSkill", SOnMsgHSkill);
        ServerManager.AddMsgListener("MsgItBuy", SOnMsgItBuy);
        ServerManager.AddMsgListener("MsgItRef", SOnMsgItRef);
        ServerManager.AddMsgListener("MsgItComb", SOnMsgItComb);
        ServerManager.AddMsgListener("MsgItUse", SOnMsgItUse);
        ClientManager.AddEventListener(NetEvent.ConnectSuccess, COnConnectSuccess);
        ClientManager.AddEventListener(NetEvent.ConnectClose, COnConnectClose);
        ClientManager.AddMsgListener("MsgChat", COnMsgChat);
        ClientManager.AddMsgListener("MsgMail", COnMsgMail);
        ClientManager.AddMsgListener("MsgLook", COnMsgLook);
        ClientManager.AddMsgListener("MsgSitu", COnMsgSitu);
        ClientManager.AddMsgListener("MsgDuel", COnMsgDuel);
        ClientManager.AddMsgListener("MsgSummon", COnMsgSummon);
        ClientManager.AddMsgListener("MsgSkill", COnMsgSkill);
        ClientManager.AddMsgListener("MsgTurnEnd", COnMsgTurnEnd);
        ClientManager.AddMsgListener("MsgTalk", COnMsgTalk);
        ClientManager.AddMsgListener("MsgCompro", COnMsgCompro);
        ClientManager.AddMsgListener("MsgPlayer", COnMsgPlayer);
        ClientManager.AddMsgListener("MsgState", COnMsgState);
        ClientManager.AddMsgListener("MsgRoomName", COnMsgRName);
        ClientManager.AddMsgListener("MsgHSkill", COnMsgHSkill);
        ClientManager.AddMsgListener("MsgItBuy", COnMsgItBuy);
        ClientManager.AddMsgListener("MsgItRef", COnMsgItRef);
        ClientManager.AddMsgListener("MsgItComb", COnMsgItComb);
        ClientManager.AddMsgListener("MsgItUse", COnMsgItUse);
        P2PManager.AddMsgListener("MsgPlayer", POnMsgPlayer);
        P2PManager.AddMsgListener("MsgMail", POnMsgMail);
        P2PManager.AddMsgListener("MsgJoin", POnMsgJoin);
        P2PManager.AddMsgListener("MsgRetry", POnMsgRetry);
        P2PManager.AddMsgListener("MsgRecon", POnMsgRecon);
        P2PManager.AddMsgListener("MsgMatch", POnMsgMatch);
        P2PManager.AddMsgListener("MsgChat", COnMsgChat);
        P2PManager.AddMsgListener("MsgLook", COnMsgLook);
        P2PManager.AddMsgListener("MsgSitu", COnMsgSitu);
        P2PManager.AddMsgListener("MsgDuel", COnMsgDuel);
        P2PManager.AddMsgListener("MsgSummon", COnMsgSummon);
        P2PManager.AddMsgListener("MsgSkill", COnMsgSkill);
        P2PManager.AddMsgListener("MsgTurnEnd", COnMsgTurnEnd);
        P2PManager.AddMsgListener("MsgTalk", COnMsgTalk);
        P2PManager.AddMsgListener("MsgCompro", COnMsgCompro);
        P2PManager.AddMsgListener("MsgState", COnMsgState);
        P2PManager.AddMsgListener("MsgHSkill", COnMsgHSkill);
        P2PManager.AddMsgListener("MsgItBuy", COnMsgItBuy);
        P2PManager.AddMsgListener("MsgItRef", COnMsgItRef);
        P2PManager.AddMsgListener("MsgItComb", COnMsgItComb);
        P2PManager.AddMsgListener("MsgItUse", COnMsgItUse);
    }
    private void Update()
    {
        if (NetManager.isServer)
        {
            ServerManager.Update();
        }
        else if (NetManager.isClient)
        {
            ClientManager.Update();
        }
        else if(P2PManager.curLobID!=0)
        {
            P2PManager.MsgUpdate();
        }
        if (NetManager.print != null)
        {
            netText.text = NetManager.print + netText.text;//新文本在上，旧文本在下
            NetManager.print = null;
        }
        if (Input.GetKey(KeyCode.C)&& Input.GetKeyDown(KeyCode.O))//显示/隐藏系统消息
        {
            sifPanel.SetActive(!sifPanel.activeSelf);
        }
    }
    public static void SendMsg(MsgBase msgBase)
    {
        if (NetManager.isServer)
        {
            foreach (ClientState cs in ServerManager.clients.Values)
            {
                ServerManager.Send(cs, msgBase);
            }
        }
        else if (NetManager.isClient)
        {
            ClientManager.Send(msgBase);
        }
        else if(P2PManager.curLobID!=0)
        {
            if(msgBase.type==MsgType.Duel)
            {
                msgBase.order = DuelManager.sendMsgInd;
                DuelManager.sendMsgDic[DuelManager.sendMsgInd] = msgBase;
                DuelManager.sendMsgInd++;
            }
            P2PManager.SafeSend(msgBase);
        }
    }
    public static void SendMsg(MsgBase msgBase, ulong id)
    {
        if (NetManager.isServer)
        {
            foreach (ClientState cs in ServerManager.clients.Values)
            {
                if (id == cs.player.id)
                {
                    ServerManager.Send(cs, msgBase);
                    break;
                }
            }
        }
        else if (NetManager.isClient)
        {
            ClientManager.Send(msgBase);
        }
        else if (P2PManager.curLobID != 0)
        {
            P2PManager.SafeSend(msgBase,id);
        }
    }
    public static Player SearchPlayer(ulong id)
    {
        if (NetManager.isServer)
        {
            foreach (ClientState cs in ServerManager.clients.Values)
            {
                if (id == cs.player.id)
                {
                    return cs.player;
                }
            }
            return null;
        }
        else
        {
            return NetManager.PlayerDic[id];
        }
    }
    public void SetPlayers()
    {
        if (SceneManager.GetActiveScene().name != "room")
            return;
        if (Time.time - refTime < 5)
            return;
        refTime = Time.time;
        foreach (var playerBar in RoomManager.playerBars)
        {
            playerBar.ClearPlayer();
        }
        if (NetManager.isServer)
        {
            int i = 0;
            foreach (var client in ServerManager.clients.Values)
            {
                RoomManager.playerBars[i].SetPlayer(client.player);
                i++;
            }
        }
        else if(NetManager.isClient)
        {
            int i = 0;
            foreach (var player in NetManager.PlayerDic.Values)
            {
                RoomManager.playerBars[i].SetPlayer(player);
                i++;
            }
        }
        else if (P2PManager.curLobID != 0)
        {
            int memberCount = SteamMatchmaking.GetNumLobbyMembers((CSteamID)P2PManager.curLobID);
            NetManager.AddPrint("SetPlayersP:" + memberCount);
            for (int i = 0; i < memberCount; i++)//预填充playersDic
            {
                CSteamID csID = SteamMatchmaking.GetLobbyMemberByIndex((CSteamID)P2PManager.curLobID, i);
                if (My.id == csID.m_SteamID)
                { continue; }
                Player p = new Player();
                p.name = SteamFriends.GetFriendPersonaName(csID);
                p.id = csID.m_SteamID;
                P2PManager.AddPlayer(p);
            }
            MsgPlayer msgPlayer = new MsgPlayer();
            P2PManager.SafeSend(msgPlayer);
        }
    }
    public void OnSysInfoBtnClick()//隐藏系统消息
    {
        sifPanel.SetActive(false);
    }
    public static WaitPan CreatWaitPan(string content)//显示等待窗口
    {
        if(waitPan!=null)
        {
            waitPan.gameObject.SetActive(true);
        }
        else
        {
            GameObject wp = Instantiate(waitPanPref);
            waitPan = wp.GetComponent<WaitPan>();
        }
        waitPan.transform.position = Camera.main.WorldToScreenPoint(Vector2.zero);
        waitPan.transform.SetParent(canvas2.transform);
        waitPan.txt.text = content;
        return waitPan;
    }
    public static string GetLastSceName(int seq=1)//seq为想获得倒数第几个sce
    {
        if (lastSceNames == null || lastSceNames.Count < seq)
        { return ""; }
        return lastSceNames[lastSceNames.Count - seq];
    }
    public static void SetLastSceName(string sceName)//设置最后一个进入的场景名
    {
        if (lastSceNames == null)
        { lastSceNames = new List<string>(); }
        lastSceNames.Add(sceName);
        if(lastSceNames.Count>4)
        { lastSceNames.RemoveAt(0); }
    }
    public static List<Item> RandomItem()
    {
        List<Item> itemList = new List<Item>();
        List<Item> randomList = new List<Item>();
        int baseItemCount = 0;//可购买Item的数量
        foreach (var it in itemDic)
        {
            if (it.Value.type==ItemType.normal)
            {
                itemList.Add(it.Value.Item);
                baseItemCount++;
            }
        }
        for (int i = 0; i < baseItemCount; i++)
        {
            int ind = Random.Range(0, itemList.Count);
            randomList.Add(itemList[ind]);
            itemList.RemoveAt(ind);
        }
        return randomList;
    }
    public static void InitMarket(List<Item> marketList)//初始化市场物品和商店物品
    {
        DuelManager.MyShopItems = new List<Item>();
        DuelManager.OppShopItems = new List<Item>();
        Queue<Item> que = new Queue<Item>();
        foreach (var item in marketList)
        {
            que.Enqueue(item);
        }
        if (My.pos == 1)//1号位先抽
        {
            for (int i = 0; i < 3; i++)//1-3个元素是1号位抽取的物品
            {
                DuelManager.MyShopItems.Add(que.Dequeue());
            }
            for (int i = 0; i < 3; i++)//4-6个元素是2号位抽取的物品
            {
                DuelManager.OppShopItems.Add(que.Dequeue());
            }
        }
        else//2号位后抽
        {
            for (int i = 0; i < 3; i++)
            {
                DuelManager.OppShopItems.Add(que.Dequeue());
            }
            for (int i = 0; i < 3; i++)
            {
                DuelManager.MyShopItems.Add(que.Dequeue());
            }
        }
        DuelManager.marketQue = que;
    }
    public void SOnListenSuccess(ClientState cs)
    {
        isServerSec = true;

        if (NetManager.udpClient == null || NetManager.udpClient.Client == null)
        { NetManager.InitUdp(NetManager.udpPort); }
        Thread udpThread = new Thread(ServerManager.UdpLoop);
        udpThread.Start();

        My.id = 1;//S端ID固定为1
        SceneManager.LoadScene("room");
    }
    public void SOnNewClient(ClientState cs)
    {
        NetManager.AddPrint("new client");
        MsgMail mail = new MsgMail { message = "new player" };
        foreach (ClientState c2 in ServerManager.clients.Values)//给其他客户端发送提示
        {
            if (c2 != cs)
                ServerManager.Send(c2, mail);
        }
    }
    public void SOnClientClose(ClientState cs)
    {
        NetManager.AddPrint(cs.player.name + " close");
        MsgMail mail = new MsgMail { message = cs.player.name + " exit" };
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
                ServerManager.Send(c, mail);
        }
        MsgPlayer outPlayer = new MsgPlayer { player = cs.player, join = false };
        foreach (ClientState c2 in ServerManager.clients.Values)
        {
            if (c2 != cs)
            {
                ServerManager.Send(c2, outPlayer);
            }
        }
        if (SceneManager.GetActiveScene().name == "room")
        {
            foreach (var playerBar in RoomManager.playerBars)
            {
                if (playerBar.player == null)
                    continue;
                if (playerBar.player.id == cs.player.id)
                {
                    playerBar.ClearPlayer();
                    break;
                }
            }
        }
        if (cs.player.id == My.oppID)
        {
            if (SceneManager.GetActiveScene().name == "duel")
            { DuelManager.GameOver(-2, delay: false); }
            else if (DuelManager.gameResult == 100)
            {
                expPanel1.Warn("对手掉线".Trans());
                SceneManager.LoadScene("room");
            }
        }
        else if(cs.player.id == My.actorID1|| cs.player.id == My.actorID2)//当旁观对象掉线时
        {
            DuelManager.GameOver(-2, delay: false);
        }
    }
    public void SOnServerClose(ClientState cs)
    {
        isServerSec = false;
        NetManager.AddPrint("your server close");
        DuelManager.Checkout(-10);
    }
    public void SOnTimer(ClientState cs)
    {
        ServerManager.CheckPing();
    }
    public void SOnMsgPlayer(ClientState cs, MsgBase msgBase)
    {
        MsgPlayer msgPlayer = (MsgPlayer)msgBase;
        if (msgPlayer.version != version)//版本不一致其实也可以在COnMsgPlayer判断
        {
            MsgMail mail = new MsgMail { message = "version not consistent", act = HostAct.Refuse };
            ServerManager.Send(cs, mail);
            return;
        }
        MsgPlayer serPlayer = new MsgPlayer { maxClient=ServerManager.maxClient};
        ServerManager.Send(cs, serPlayer);//发送自己的玩家信息
        MsgRoomName msgRoomName = new MsgRoomName();
        ServerManager.Send(cs, msgRoomName);//让新来的客户端同步房间名
        ulong randomID;//随机出新ID并赋值给msgPlayer.player
        do
        {
            randomID = (ulong)Random.Range(2, 1001);//因为1被S端占用，所以从2开始随机
        } while (ServerManager.clients.Values.Any(c => c.player.id == randomID));
        msgPlayer.player.id = randomID;
        cs.player = msgPlayer.player;
        if (SceneManager.GetActiveScene().name == "room")
        {
            foreach (var playerBar in RoomManager.playerBars)//同步playerBar
            {
                if (playerBar.player == null)
                {
                    playerBar.SetPlayer(msgPlayer.player);
                    break;
                }
            }
        }
        foreach (ClientState c1 in ServerManager.clients.Values)
        {
            if (c1 != cs)
            {
                MsgPlayer newPlayer = new MsgPlayer { player = cs.player };
                ServerManager.Send(c1, newPlayer);//将新来的玩家信息发给已有的玩家
                MsgPlayer oldPlayer = new MsgPlayer { player = c1.player };
                ServerManager.Send(cs, oldPlayer);//将已有的玩家信息发给新来的玩家
            }
        }
        MsgPlayer selfPlayer = new MsgPlayer { player = cs.player, self = true };
        ServerManager.Send(cs, selfPlayer);
    }
    public void SOnMsgState(ClientState cs, MsgBase msgBase)
    {
        MsgState msgState = (MsgState)msgBase;
        cs.player.state = msgState.state;
        cs.player.score = msgState.score;
        if (msgState.state == PlayState.Wait)
        {
            cs.player.turnTime = msgState.turnTime;
            cs.player.startEnergy = msgState.startEnergy;
            cs.player.startCash = msgState.startCash;
            cs.player.exHomeHP = msgState.exHP;
            cs.player.password = msgState.password;
            cs.player.winStreak = msgState.winStreak;
        }
        if (SceneManager.GetActiveScene().name == "room")
        {
            foreach (var playerBar in RoomManager.playerBars)
            {
                if (playerBar.player.id == cs.player.id)
                {
                    playerBar.SetPlayer(cs.player);
                    break;
                }
            }
        }
        else if (cs.player.id == My.actorID1 || cs.player.id == My.actorID2)
        {
            if (cs.player.state != PlayState.Duel)//当未同步情况旁观对象就离开时
            { DuelManager.GameOver(-2, delay: false); }
        }
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
                ServerManager.Send(c, msgState);
        }
    }
    public void SOnMsgChat(ClientState cs, MsgBase msgBase)
    {
        MsgChat msgChat = (MsgChat)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
                ServerManager.Send(c, msgChat);
        }
        if (SceneManager.GetActiveScene().name != "room")
            return;
        RoomManager.chatText.text += cs.player.name + ":" + msgChat.message + "\n";
    }
    public void SOnMsgPing(ClientState cs, MsgBase msgBase)
    {
        cs.lastPingTime = ServerManager.GetTimeStamp();
        MsgPong msgPong = new MsgPong();
        ServerManager.Send(cs, msgPong);
    }
    public void SOnMsgLook(ClientState cs, MsgBase msgBase)
    {
        MsgLook look = (MsgLook)msgBase;
        if (look.targetID == My.id)
        {
            if (DuelManager.instance != null && DuelManager.instance.endPanel.activeSelf)//游戏已结束
            {
                MsgSitu msgSitu = new MsgSitu();
                msgSitu.situ = new Situation();
                SendMsg(msgSitu);
            }
            else
            { My.newSpect = true; }
        }
        else
        {
            foreach (ClientState c in ServerManager.clients.Values)
            {
                if (look.targetID == c.player.id)
                {
                    ServerManager.Send(c, look);
                    break;
                }
            }
        }
    }
    public void SOnMsgSitu(ClientState cs, MsgBase msgBase)
    {
        MsgSitu msgSitu = (MsgSitu)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
                ServerManager.Send(c, msgSitu);
        }
        if (msgSitu.id == My.actorID1 && !LookManager.haveSync)//如果是自己旁观的人且之前没有同步过
        {
            LookManager.SyncSitu(msgSitu.situ);
        }
    }
    public void SOnMsgJoin(ClientState cs, MsgBase msgBase)
    {
        MsgJoin join = (MsgJoin)msgBase;
        int firstPos = Random.Range(1, 3);
        MsgDuel msgDuel = new MsgDuel { firstPosition = firstPos };
        List<Item> radList = RandomItem();
        msgDuel.randomList = radList;
        msgDuel.asName = join.asName;
        msgDuel.group = join.group;
        msgDuel.homeSkill = join.homeSkill;
        if (join.targetID == My.id && SceneManager.GetActiveScene().name == "room")//如果对方加入的是自己的待战
        {
            My.ident = Identity.Duelist;
            My.pos = 1;
            My.firstPosition = firstPos;
            My.oppID = join.id;
            My.oppScore = cs.player.score;
            My.newSpect = false;
            InitMarket(msgDuel.randomList);
            My.OppAsName = join.asName;
            My.OppGroup = join.group;
            My.OppHomeSki = join.homeSkill;
            My.MyGroup = My.selGroup;
            My.MyHomeSki = My.selHS;
            My.MyAsName = My.selAsName;
            EnterDuel();
            //将自己的阵容打包成msgDuel发给对方
            MsgDuel sendDuel = new MsgDuel { firstPosition = firstPos };
            sendDuel.targetID = join.id;
            sendDuel.position = 2;
            sendDuel.firstPosition = firstPos;
            sendDuel.randomList = radList;
            ServerManager.Send(cs,sendDuel);
        }
        else//如果加入的是其他客户端的待战
        {
            foreach (ClientState c in ServerManager.clients.Values)
            {
                if (join.targetID == c.player.id)
                {
                    msgDuel.position = 1;
                    msgDuel.id = join.id;
                    ServerManager.Send(c, msgDuel);
                    break;
                }
            }
        }
    }
    public void SOnMsgDuel(ClientState cs, MsgBase msgBase)
    {
        MsgDuel msgDuel = (MsgDuel)msgBase;
        if (msgDuel.id == My.oppID && SceneManager.GetActiveScene().name == "room")//如果是发给自己,此时自己肯定是加入待战的一方
        {
            My.OppAsName = msgDuel.asName;
            My.OppGroup = msgDuel.group;
            My.OppHomeSki = msgDuel.homeSkill;
            My.MyGroup = My.selGroup;
            My.MyHomeSki = My.selHS;
            My.MyAsName = My.selAsName;
            EnterDuel();
        }
        else//如果是发给别人，则直接转发
        {
            foreach (ClientState c in ServerManager.clients.Values)
            {
                if (msgDuel.targetID == c.player.id)
                {
                    ServerManager.Send(c, msgDuel);
                    break;
                }
            }
        }
    }
    public void SOnMsgSummon(ClientState cs, MsgBase msgBase)
    {
        MsgSummon msgSummon = (MsgSummon)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgSummon); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgSummon.id == My.oppID)
        {
            MonsterData monsterData = monDataDic[msgSummon.bmName];
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = monsterData.name, pos = My.OppPos };
            db.coords.Add(new Coord { posX = msgSummon.IndexX, posY = msgSummon.IndexY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSummon.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            MonsterData monsterData = monDataDic[msgSummon.bmName];
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = monsterData.name, pos = My.at1Pos };
            db.coords.Add(new Coord { posX = msgSummon.IndexX, posY = msgSummon.IndexY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSummon.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            MonsterData monsterData = monDataDic[msgSummon.bmName];
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = monsterData.name, pos = My.at2Pos };
            db.coords.Add(new Coord { posX = msgSummon.IndexX, posY = msgSummon.IndexY });
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgSkill(ClientState cs, MsgBase msgBase)
    {
        MsgSkill msgSkill = (MsgSkill)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgSkill); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgSkill.id == My.oppID)
        {
            BattleMonster source = DuelManager.SearchMonster(msgSkill.sourceX, msgSkill.sourceY);
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = msgSkill.skill, skBmCod = new Coord { posX = source.posX, posY = source.posY }, pos = source.ownerPos };
            db.coords = msgSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSkill.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            BattleMonster source = DuelManager.SearchMonster(msgSkill.sourceX, msgSkill.sourceY);
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = msgSkill.skill, skBmCod = new Coord { posX = source.posX, posY = source.posY }, pos = source.ownerPos };
            db.coords = msgSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSkill.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            BattleMonster source = DuelManager.SearchMonster(msgSkill.sourceX, msgSkill.sourceY);
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = msgSkill.skill, skBmCod = new Coord { posX = source.posX, posY = source.posY }, pos = source.ownerPos };
            db.coords = msgSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgHSkill(ClientState cs, MsgBase msgBase)
    {
        MsgHSkill msgHSkill = (MsgHSkill)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgHSkill); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgHSkill.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = msgHSkill.homeSkill, pos = My.OppPos };
            db.coords = msgHSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgHSkill.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = msgHSkill.homeSkill, pos = My.at1Pos };
            db.coords = msgHSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgHSkill.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = msgHSkill.homeSkill, pos = My.at2Pos };
            db.coords = msgHSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgTurnEnd(ClientState cs, MsgBase msgBase)
    {
        MsgTurnEnd msgTurnEnd = (MsgTurnEnd)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgTurnEnd); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgTurnEnd.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgTurnEnd.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgTurnEnd.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgTalk(ClientState cs, MsgBase msgBase)
    {
        MsgTalk msgTalk = (MsgTalk)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgTalk); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgTalk.id == My.oppID)
        {
            DuelManager.OppBubble.text.text = msgTalk.message.Trans();
            DuelManager.OppBubble.Show();
            SoundManager.PlaySV(SoundManager.instance.dChatSV);
        }
        else if (msgTalk.id == My.actorID1)
        {

        }
        else if (msgTalk.id == My.actorID2)
        {

        }
    }
    public void SOnMsgCompro(ClientState cs, MsgBase msgBase)
    {
        MsgCompro msgCompro = (MsgCompro)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgCompro); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgCompro.id == My.oppID)
        {
            if (msgCompro.answer)//对方同意求和
            {
                DuelManager.GameOver(0, delay: false);
                return;
            }
            if (msgCompro.tie)//求和
            {
                askPanel.gameObject.SetActive(true);
                askPanel.SetPan("求和询问B".Trans(), TieBtn.AnsYesClick, TieBtn.NoClick);
            }
            else//投降
            {
                expPanel1.Warn("对手投降了".Trans());
                DuelManager.GameOver(1, delay: false);
            }
        }
        else if (msgCompro.id == My.actorID1)
        {
            if (msgCompro.answer)//对方同意求和
            {
                DuelManager.GameOver(0, delay: false);
                return;
            }
            else if (!msgCompro.tie)
            {
                if (My.at1Pos == 1)
                { DuelManager.GameOver(-4, delay: false); }//1号玩家投降
                else
                { DuelManager.GameOver(4, delay: false); }//2号玩家投降
            }
        }
        else if (msgCompro.id == My.actorID2)
        {
            if (msgCompro.answer)//对方同意求和
            {
                DuelManager.GameOver(0, delay: false);
                return;
            }
            else if (!msgCompro.tie)
            {
                if (My.at2Pos == 1)
                { DuelManager.GameOver(-4, delay: false); }
                else
                { DuelManager.GameOver(4, delay: false); }
            }
        }
    }
    public void SOnMsgItBuy(ClientState cs, MsgBase msgBase)
    {
        MsgItBuy msgItBuy = (MsgItBuy)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgItBuy); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgItBuy.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItBuy.item, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItBuy.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItBuy.item, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItBuy.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItBuy.item, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgItRef(ClientState cs, MsgBase msgBase)
    {
        MsgItRef msgItRef = (MsgItRef)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgItRef); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgItRef.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItRef.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItRef.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgItComb(ClientState cs, MsgBase msgBase)
    {
        MsgItComb msgItComb = (MsgItComb)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgItComb); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgItComb.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItComb.item, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItComb.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItComb.item, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItComb.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItComb.item, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void SOnMsgItUse(ClientState cs, MsgBase msgBase)
    {
        MsgItUse msgItUse = (MsgItUse)msgBase;
        foreach (ClientState c in ServerManager.clients.Values)
        {
            if (c != cs)
            { ServerManager.Send(c, msgItUse); }
        }
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        if (msgItUse.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = msgItUse.item, pos = My.OppPos };
            db.coords.Add(new Coord { posX = msgItUse.targetX, posY = msgItUse.targetY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItUse.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = msgItUse.item, pos = My.at1Pos };
            db.coords.Add(new Coord { posX = msgItUse.targetX, posY = msgItUse.targetY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItUse.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = msgItUse.item, pos = My.at2Pos };
            db.coords.Add(new Coord { posX = msgItUse.targetX, posY = msgItUse.targetY });
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnConnectSuccess()
    {
        isClientSec = true;
        SceneManager.LoadScene("room");
    }
    public void COnConnectClose()
    {
        isClientSec = false;
        NetManager.AddPrint("your client close");
        expPanel1.Warn("与服务端断开连接".Trans());
        DuelManager.Checkout(-10);
        SceneManager.LoadScene("mainMenu");
    }
    public void COnMsgRName(MsgBase msgBase)
    {
        MsgRoomName msgRoomName = (MsgRoomName)msgBase;
        My.roomName = msgRoomName.roomName;
        if (SceneManager.GetActiveScene().name != "room")
            return;
        RoomManager.roomName.text = My.roomName.FiltName(GameConfig.bloRmNa);
    }
    public void COnMsgChat(MsgBase msgBase)
    {
        MsgChat msgChat = (MsgChat)msgBase;
        if (SceneManager.GetActiveScene().name != "room")
            return;
        string name = SearchPlayer(msgChat.id).name;
        RoomManager.chatText.text += name + ":" + msgChat.message + "\n";
    }
    public void COnMsgPlayer(MsgBase msgBase)
    {
        MsgPlayer msgPlayer = (MsgPlayer)msgBase;
        if(msgPlayer.maxClient>0)//同步服务端的玩家上限
        { 
            ServerManager.maxClient = msgPlayer.maxClient;
            if (SceneManager.GetActiveScene().name == "room")//同步PlayerBar数量
            {
                if (ServerManager.maxClient < RoomManager.playerBars.Count)//当PlayerBar数量多于maxClient
                {
                    int differ = RoomManager.playerBars.Count - ServerManager.maxClient;
                    for (int i = RoomManager.playerBars.Count-1; i >=0; i--)
                    {
                        if (differ <= 0)
                        { break; }
                        if (RoomManager.playerBars[i].player != null)
                        { continue; }
                        Destroy(RoomManager.playerBars[i].gameObject);
                        RoomManager.playerBars.RemoveAt(i);
                        differ--;
                    }
                }
                else if (ServerManager.maxClient > RoomManager.playerBars.Count)//当PlayerBar数量少于maxClient
                {
                    int differ = ServerManager.maxClient- RoomManager.playerBars.Count;
                    for (int i = 0; i < differ; i++)
                    {
                        GameObject barObj = Instantiate(RoomManager.playerBarPref, RoomManager.playersPan.transform);
                        PlayerBar playerBar = barObj.GetComponent<PlayerBar>();
                        playerBar.ClearPlayer();
                        RoomManager.playerBars.Add(playerBar);
                    }
                }
            }
        }
        if (msgPlayer.self == true)//得到S端分配的ID
        {
            My.id = msgPlayer.player.id;
        }
        else if (!msgPlayer.join)//当有其他玩家退出
        {
            ClientManager.playerDic.Remove(msgPlayer.player.id);
            if (msgPlayer.player.id == My.oppID)//当退出的是自己正在对战的对手时
            {
                if (SceneManager.GetActiveScene().name == "duel")
                { DuelManager.GameOver(-2, delay: false); }
                else if (DuelManager.gameResult == 100)
                {
                    expPanel1.Warn("对手掉线".Trans());
                    SceneManager.LoadScene("room");
                }
            }
            else if (msgPlayer.player.id == My.actorID1 || msgPlayer.player.id == My.actorID2)//当旁观对象掉线时
            {
                DuelManager.GameOver(-2, delay: false);
            }
        }
        else//新玩家加入,或者自己刚加入
        {
            ClientManager.playerDic.Add(msgPlayer.player.id, msgPlayer.player);
        }
        if (SceneManager.GetActiveScene().name == "room")
        {
            if (!msgPlayer.join)//当有其他玩家退出
            {
                foreach (var playerBar in RoomManager.playerBars)
                {
                    if (playerBar.player == null)
                        continue;
                    if (playerBar.player.id == msgPlayer.player.id)
                    {
                        playerBar.ClearPlayer();
                        break;
                    }
                }
            }
            else if(!msgPlayer.self)//新玩家加入,或者自己刚加入
            {
                foreach (var playerBar in RoomManager.playerBars)
                {
                    if (playerBar.player == null)
                    {
                        playerBar.SetPlayer(msgPlayer.player);
                        break;
                    }
                }
            }
        }
    }
    public void COnMsgState(MsgBase msgBase)
    {
        MsgState msgState = (MsgState)msgBase;
        NetManager.PlayerDic[msgState.id].state = msgState.state;
        NetManager.PlayerDic[msgState.id].score = msgState.score;
        if (msgState.state == PlayState.Wait)
        {
            NetManager.PlayerDic[msgState.id].turnTime = msgState.turnTime;
            NetManager.PlayerDic[msgState.id].startEnergy = msgState.startEnergy;
            NetManager.PlayerDic[msgState.id].startCash = msgState.startCash;
            NetManager.PlayerDic[msgState.id].exHomeHP = msgState.exHP;
            NetManager.PlayerDic[msgState.id].password = msgState.password;
            NetManager.PlayerDic[msgState.id].winStreak = msgState.winStreak;
        }
        if (SceneManager.GetActiveScene().name == "room")
        {
            foreach (var playerBar in RoomManager.playerBars)
            {
                if (playerBar.player == null)
                    continue;
                if (playerBar.player.id == msgState.id)
                {
                    playerBar.SetPlayer(NetManager.PlayerDic[msgState.id]);
                    break;
                }
            }
        }
        else if (msgState.id == My.actorID1 || msgState.id == My.actorID2)
        {
            if (msgState.state != PlayState.Duel)//当未同步情况旁观对象就离开时
            { DuelManager.GameOver(-2, delay: false); }
        }
    }
    public void COnMsgMail(MsgBase msgBase)
    {
        MsgMail msgMail = (MsgMail)msgBase;
        NetManager.AddPrint(msgMail.message);
        if (msgMail.act == HostAct.Kick)
        {
            expPanel2.Warn("你被请出了房间".Trans());
            ClientManager.Close();
        }
        else if(msgMail.act == HostAct.Refuse)
        {
            expPanel2.Warn("与服务端游戏版本不一致".Trans());
            ClientManager.Close();
        }
    }
    public void COnMsgLook(MsgBase msgBase)
    {
        MsgLook look = (MsgLook)msgBase;
        if (look.targetID != My.id)
            return;
        if (DuelManager.instance!=null&&DuelManager.instance.endPanel.activeSelf)//游戏已结束
        {
            MsgSitu msgSitu = new MsgSitu();
            msgSitu.situ = new Situation();
            SendMsg(msgSitu);
        }
        else
        { My.newSpect = true; }
    }
    public void COnMsgSitu(MsgBase msgBase)
    {
        MsgSitu msgSitu = (MsgSitu)msgBase;
        if (msgSitu.id == My.actorID1 && !LookManager.haveSync)//如果是自己旁观的人且之前没有同步过
        {
            LookManager.SyncSitu(msgSitu.situ);
        }
    }
    public void COnMsgDuel(MsgBase msgBase)
    {
        if (SceneManager.GetActiveScene().name != "room")
            return;
        MsgDuel duel = (MsgDuel)msgBase;
        if (My.State == PlayState.Wait)//如果自己是被加入的一方，发送一条自己的MsgDuel
        {
            MsgDuel sendDuel = new MsgDuel();
            sendDuel.targetID = duel.id;
            sendDuel.position = duel.position == 1 ? 2 : 1;
            sendDuel.firstPosition = duel.firstPosition;
            sendDuel.randomList = duel.randomList;
            SendMsg(sendDuel);
        }
        if (My.oppID != 0)
        {
            NetManager.AddPrint("COMD1");
            return;
        }
        My.ident = Identity.Duelist;
        My.pos = duel.position;
        My.firstPosition = duel.firstPosition;
        My.oppID = duel.id;
        My.oppScore = NetManager.PlayerDic[duel.id].score;
        My.newSpect = false;
        My.OppAsName = duel.asName;
        My.OppGroup = duel.group;
        My.OppHomeSki = duel.homeSkill;
        My.MyGroup = My.selGroup;
        My.MyHomeSki = My.selHS;
        My.MyAsName = My.selAsName;
        InitMarket(duel.randomList);
        EnterDuel();
    }
    public void COnMsgSummon(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgSummon msgSummon = (MsgSummon)msgBase;
        if (msgSummon.id == My.oppID)
        {
            MonsterData monsterData = monDataDic[msgSummon.bmName];
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = monsterData.name, pos = My.OppPos };
            db.coords.Add(new Coord { posX = msgSummon.IndexX, posY = msgSummon.IndexY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSummon.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            MonsterData monsterData = monDataDic[msgSummon.bmName];
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = monsterData.name, pos = My.at1Pos };
            db.coords.Add(new Coord { posX = msgSummon.IndexX, posY = msgSummon.IndexY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSummon.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            MonsterData monsterData = monDataDic[msgSummon.bmName];
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = monsterData.name, pos = My.at2Pos };
            db.coords.Add(new Coord { posX = msgSummon.IndexX, posY = msgSummon.IndexY });
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgSkill(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgSkill msgSkill = (MsgSkill)msgBase;
        if (msgSkill.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = msgSkill.skill, skBmCod = new Coord { posX = msgSkill.sourceX, posY = msgSkill.sourceY }, pos = My.OppPos };
            db.coords = msgSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSkill.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            BattleMonster source = DuelManager.SearchMonster(msgSkill.sourceX, msgSkill.sourceY);
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = msgSkill.skill, skBmCod = new Coord { posX = msgSkill.sourceX, posY = msgSkill.sourceY }, pos = My.at1Pos };
            db.coords = msgSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgSkill.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            BattleMonster source = DuelManager.SearchMonster(msgSkill.sourceX, msgSkill.sourceY);
            DuelBehav db = new DuelBehav { behType = BehType.Sk, sk = msgSkill.skill, skBmCod = new Coord { posX = msgSkill.sourceX, posY = msgSkill.sourceY }, pos = My.at2Pos };
            db.coords = msgSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgHSkill(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgHSkill msgHSkill = (MsgHSkill)msgBase;
        if (msgHSkill.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = msgHSkill.homeSkill, pos = My.OppPos };
            db.coords = msgHSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgHSkill.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = msgHSkill.homeSkill, pos = My.at1Pos };
            db.coords = msgHSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgHSkill.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.HomeSk, homeSk = msgHSkill.homeSkill, pos = My.at2Pos };
            db.coords = msgHSkill.coords;
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgTurnEnd(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgTurnEnd msgTurnEnd = (MsgTurnEnd)msgBase;
        if (msgTurnEnd.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgTurnEnd.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgTurnEnd.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.EndTurn, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgTalk(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgTalk msgTalk = (MsgTalk)msgBase;
        if (msgTalk.id == My.oppID)
        {
            DuelManager.OppBubble.text.text = msgTalk.message.Trans();
            DuelManager.OppBubble.Show();
            SoundManager.PlaySV(SoundManager.instance.dChatSV);
        }
        else if (msgTalk.id == My.actorID1)
        {

        }
        else if (msgTalk.id == My.actorID2)
        {

        }
    }
    public void COnMsgCompro(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgCompro msgCompro = (MsgCompro)msgBase;
        if (msgCompro.id == My.oppID)
        {
            if (msgCompro.answer)//对方同意求和
            {
                expPanel1.Warn("对方同意了你的求和".Trans());
                DuelManager.GameOver(0, delay: false);
                return;
            }
            if (msgCompro.tie)//求和
            {
                askPanel.gameObject.SetActive(true);
                askPanel.SetPan("求和询问B".Trans(), TieBtn.AnsYesClick, TieBtn.NoClick);
            }
            else//投降
            {
                expPanel1.Warn("对手投降了".Trans());
                DuelManager.GameOver(1, delay: false);
            }
        }
        else if (msgCompro.id == My.actorID1)
        {
            if (msgCompro.answer)//对方同意求和
            {
                DuelManager.GameOver(0, delay: false);
                return;
            }
            else if (!msgCompro.tie)
            {
                if (My.at1Pos == 1)
                { DuelManager.GameOver(-4, delay: false); }//1号玩家投降
                else
                { DuelManager.GameOver(4, delay: false); }//2号玩家投降
            }
        }
        else if (msgCompro.id == My.actorID2)
        {
            if (msgCompro.answer)//对方同意求和
            {
                DuelManager.GameOver(0, delay: false);
                return;
            }
            else if (!msgCompro.tie)
            {
                if (My.at2Pos == 1)
                { DuelManager.GameOver(-4, delay: false); }
                else
                { DuelManager.GameOver(4, delay: false); }
            }
        }
    }
    public void COnMsgItBuy(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgItBuy msgItBuy = (MsgItBuy)msgBase;
        if (msgItBuy.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItBuy.item, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItBuy.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItBuy.item, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItBuy.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItBuy.item, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgItRef(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgItRef msgItRef = (MsgItRef)msgBase;
        if (msgItRef.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItRef.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Refresh,  pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItRef.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgItComb(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgItComb msgItComb = (MsgItComb)msgBase;
        if (msgItComb.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItComb.item, pos = My.OppPos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItComb.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItComb.item, pos = My.at1Pos };
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItComb.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Get, item = msgItComb.item, pos = My.at2Pos };
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void COnMsgItUse(MsgBase msgBase)
    {
        if (DuelManager.instance == null)//如果旁观客户端还没跳转到决斗场景
            return;
        MsgItUse msgItUse = (MsgItUse)msgBase;
        if (msgItUse.id == My.oppID)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = msgItUse.item, pos = My.OppPos };
            db.coords.Add(new Coord { posX = msgItUse.targetX, posY = msgItUse.targetY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItUse.id == My.actorID1)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = msgItUse.item, pos = My.at1Pos };
            db.coords.Add(new Coord { posX = msgItUse.targetX, posY = msgItUse.targetY });
            DuelManager.tape.dbTape.Add(db);
        }
        else if (msgItUse.id == My.actorID2)
        {
            if (!LookManager.haveSync)//如果之前还未同步场景
                return;
            DuelBehav db = new DuelBehav { behType = BehType.Use, item = msgItUse.item, pos = My.at2Pos };
            db.coords.Add(new Coord { posX = msgItUse.targetX, posY = msgItUse.targetY });
            DuelManager.tape.dbTape.Add(db);
        }
    }
    public void POnMsgPlayer(MsgBase msgBase)
    {
        MsgPlayer msgPlayer = (MsgPlayer)msgBase;
        P2PManager.AddPlayer(msgPlayer.player);
        if (msgPlayer.join)//如果收到的是刚进房间的玩家的msgPlayer,则发一条自己的Msg给对方同步
        {
            int score = 0;
            int winStreak = 0;
            if (My.duelMode == DuelMode.Casual || My.duelMode == DuelMode.Room)
            {
                score = My.Score;
                winStreak = My.WinStreak;
            }
            else//若是排位模式，就赋值排位分
            { }
            MsgPlayer myMsg = new MsgPlayer { join = false };
            myMsg.player.score = score;
            myMsg.player.winStreak = winStreak;
            P2PManager.SafeSend(myMsg, msgPlayer.id);
        }
        if (SceneManager.GetActiveScene().name == "room")
        {
            foreach (var playerBar in RoomManager.playerBars)
            {
                if (playerBar.player != null && playerBar.player.id == msgPlayer.id)//如果已经有对应的玩家条
                {
                    playerBar.SetPlayer(msgPlayer.player);
                    return;
                }
            }
            foreach (var pb in RoomManager.playerBars)
            {
                if (pb.player == null)
                {
                    pb.SetPlayer(msgPlayer.player);
                    break;
                }
            }
        }
    }
    public void POnMsgMail(MsgBase msgBase)
    {
        MsgMail msgMail = (MsgMail)msgBase;
        NetManager.AddPrint(msgMail.message);
        if(msgMail.act== HostAct.Kick)
        {
            expPanel2.Warn("你被请出了房间".Trans());
            P2PManager.SafeLeave();
            SceneManager.LoadScene("mainMenu");
        }
    }
    public void POnMsgJoin(MsgBase msgBase)
    {
        string idStr = SteamMatchmaking.GetLobbyMemberData((CSteamID)P2PManager.curLobID, (CSteamID)msgBase.id, "oppID");
        ulong id2 = ulong.Parse(idStr);
        if(id2!=0)//如果发送者已经有对手
        {
            NetManager.AddPrint("POMJ1");
            return;
        }
        MsgJoin join = (MsgJoin)msgBase;
        int firstPos = Random.Range(1, 3);
        List<Item> radList = RandomItem();
        Player source = SearchPlayer(join.id);
        if (join.targetID == My.id && My.oppID == 0)//如果对方加入的是自己的待战
        {
            My.ident = Identity.Duelist;
            My.pos = 1;
            My.firstPosition = firstPos;
            My.oppID = join.id;
            My.oppScore = source.score;
            My.newSpect = false;
            InitMarket(radList);
            My.OppAsName = join.asName;
            My.OppGroup = join.group;
            My.OppHomeSki = join.homeSkill;
            My.MyGroup = My.selGroup;
            My.MyHomeSki = My.selHS;
            My.MyAsName = My.selAsName;
            EnterDuel();
            //将自己的阵容打包成msgDuel发给对方
            MsgDuel sendDuel = new MsgDuel { firstPosition = firstPos };
            sendDuel.targetID = join.id;
            sendDuel.position = 2;
            sendDuel.randomList = radList;
            P2PManager.SafeSend(sendDuel, join.id);
        }
    }
    public void POnMsgMatch(MsgBase msgBase)
    {
        if (SceneManager.GetActiveScene().name == "duel")
            return;
        MsgMatch match = (MsgMatch)msgBase;
        //NetManager.AddPrintT("PMM" + match.id.ToString());
        if (!P2PManager.playerDic.ContainsKey(match.id))
        {
            CSteamID csID = (CSteamID)match.id;
            Player p = new Player();
            p.name = SteamFriends.GetFriendPersonaName(csID);
            p.id = csID.m_SteamID;
            P2PManager.AddPlayer(p);
        }
        P2PManager.playerDic[match.id].score = match.score;
        P2PManager.playerDic[match.id].winStreak = match.winStreak;
        My.ident = Identity.Duelist;
        My.oppID = match.id;
        My.oppScore = NetManager.PlayerDic[match.id].score;
        My.newSpect = false;
        if(match.position>0)//自己是房客，收到房主发来的MsgMatch
        {
            My.pos = match.position;
            My.firstPosition = match.firstPosition;
            InitMarket(match.randomList);
        }
        else if(MatchPan.radList == null)//自己是房主，且还未随机对战信息
        {
            int firstPos = Random.Range(1, 3);
            My.pos = 1;
            My.firstPosition = firstPos;
            MatchPan.radList = RandomItem();
            InitMarket(MatchPan.radList);
        }
        My.OppGroup = match.group;
        My.OppAsName = match.asName;
        My.OppHomeSki = match.homeSkill;
        My.MyGroup = My.selGroup;
        My.MyHomeSki = My.selHS;
        My.MyAsName = My.selAsName;
        EnterDuel();
    }
    public void POnMsgRetry(MsgBase msgBase)
    {
        if (DuelManager.sendMsgDic == null)
            return;
        MsgRetry retry = (MsgRetry)msgBase;
        if (retry.ind < 0)//对面还未对recMsgInd真初始化
        {
            retry.ind = DuelManager.sendMsgInd-1;//就根据最新那次行动赋值
        }
        if (retry.ind % 10000 == 0)//我方还未进行任何行动
        { return; }
        if (DuelManager.sendMsgDic.ContainsKey(retry.ind))
        {
            P2PManager.SafeSend(DuelManager.sendMsgDic[retry.ind], retry.id);
        }
        else if (DuelManager.sendMsgInd > retry.ind)//如果对面请求以前的消息但字典里又缺失
        {
            NetManager.AddPrint("POMR errorA:" + retry.ind);
        }
    }
    public void POnMsgRecon(MsgBase msgBase)
    {
        MsgRecon recon = (MsgRecon)msgBase;
        if (recon.id == My.oppID)
        {
            if(recon.mark == "A")//收到A需要进行回应
            {
                MsgRecon msgB = new MsgRecon { mark = "B" };
                P2PManager.SafeSend(msgB, recon.id);
            }
            if (My.ident == Identity.Reconn)//自己是断线方
            {
                StopRecon();
                My.ident = Identity.Duelist;
            }
            waitPan.gameObject.SetActive(false);
            DuelManager.Continue();
        }
    }
    private void InitDic()
    {
        monDataDic = new Dictionary<string, MonsterData>();
        grBgmDic = new Dictionary<Group, AudioClip>();
        btnSvDic = new Dictionary<BtnType, AudioClip>();
        homeSkiDic = new Dictionary<HomeSkill, HomeSkiBase>();
        autoEffDic = new Dictionary<AutoEffect, PassiveBase>();
        skillDic = new Dictionary<Skill, SkillBase>();
        stateDic = new Dictionary<State, StateBase>();
        itemDic = new Dictionary<Item, ItemBase>();
        groupDic = new Dictionary<Group, GroupData>();
        stateSprDic = new Dictionary<State, Sprite>();
        itemSprDic = new Dictionary<Item, ItemSpr>();
        skillSprDic = new Dictionary<Skill, Sprite>();
        tutorDic = new Dictionary<Tutorial, Dictionary<int, TutorItem[]>>();
        dChatDic = new Dictionary<int, DChat>();
        TextAsset skiSprTA = Resources.Load<TextAsset>("Text/SkillSprite");
        string skiSprText = skiSprTA.text;
        JsonData spJd = JsonMapper.ToObject(skiSprText);
        foreach (JsonData jd in spJd)//填充skillSprDic
        {
            Skill ski = (Skill)Enum.Parse(typeof(Skill), jd["enum"].ToString());
            Sprite spr = Resources.Load<Sprite>("Sprites/Skill/" + jd["spr"].ToString());
            skillSprDic.Add(ski, spr);
        }
        TextAsset itSprTA = Resources.Load<TextAsset>("Text/ItemSprite");
        string itSprText = itSprTA.text;
        JsonData ipJd = JsonMapper.ToObject(itSprText);
        foreach (JsonData jd in ipJd)//填充itemSprDic
        {
            Item item = (Item)Enum.Parse(typeof(Item), jd["item"].ToString());
            ItemSpr itemSpr = new ItemSpr();
            itemSpr.spr = Resources.Load<Sprite>("Sprites/Item/" + jd["spr"].ToString());
            itemSpr.sprU = Resources.Load<Sprite>("Sprites/Item/" + jd["spr"].ToString()+"U");
            itemSprDic.Add(item, itemSpr);
        }
        TextAsset stSprTA = Resources.Load<TextAsset>("Text/StateSprite");
        string stSprText = stSprTA.text;
        JsonData stpJd = JsonMapper.ToObject(stSprText);
        foreach (JsonData jd in stpJd)//填充stateSprDic
        {
            State state = (State)Enum.Parse(typeof(State), jd["state"].ToString());
            Sprite spr = Resources.Load<Sprite>("Sprites/State/" + jd["spr"].ToString());
            //if(spr==null)
            //{ NetManager.AddPrint(state.ToString() + "null"); }
            stateSprDic.Add(state, spr);
        }

        TextAsset dChatTA = Resources.Load<TextAsset>("Text/DuelChat");
        string dChatText = dChatTA.text;
        JsonData dcJd = JsonMapper.ToObject(dChatText);
        foreach (JsonData jd in dcJd)//填充dcDic
        {
            DChat dc1 = new DChat();
            //如果存档里没有修改快捷键位，则kc根据dcJd里的默认快捷键来
            dc1.kc= (KeyCode)Enum.Parse(typeof(KeyCode), jd["KeyCode"].ToString());
            dc1.order = int.Parse(jd["Order"].ToString());
            dc1.text = jd["Text"].ToString();
            dChatDic[dc1.order] = dc1;
        }
        Resources.UnloadAsset(skiSprTA);//释放内存
        Resources.UnloadAsset(itSprTA);
        Resources.UnloadAsset(stSprTA);
        Resources.UnloadAsset(dChatTA);
        foreach (GroupData gd in groupList.groups)//填充monDataDic
        {
            groupDic.Add(gd.group, gd);//填充groupDic
            foreach (var monsterData in gd.monsters)
            {
                //Debug.Log(monsterData.name);
                monDataDic.Add(monsterData.name, monsterData);
            }
        }
        foreach (var item in instance.tutList.items)//填充教程字典
        {
            if (!tutorDic.ContainsKey(item.tutorial) || tutorDic[item.tutorial] == null)
            { tutorDic[item.tutorial] = new Dictionary<int, TutorItem[]>(); }
            if (!tutorDic[item.tutorial].ContainsKey(item.page) || tutorDic[item.tutorial][item.page] == null)
            { tutorDic[item.tutorial][item.page] = new TutorItem[6]; }
            tutorDic[item.tutorial][item.page][item.order] = item;
        }
        Record.LoadMonColl();
    }
    private static void InitClass()
    {
        //基地技能
        Charge charge = new Charge();
        Impact impact = new Impact();
        Supply supply = new Supply();
        Broadcast broadcast = new Broadcast();
        Punish punish = new Punish();
        //被动技
        NullPassive nullPassive = new NullPassive();
        PEner1 pEner1 = new PEner1();
        PEner2 pEner2 = new PEner2();
        MEner1 mEner1 = new MEner1();
        MEner2 mEner2 = new MEner2();
        PREner1 pREner1 = new PREner1();
        PREner2 pREner2 = new PREner2();
        MREner1 mREner1 = new MREner1();
        MREner2 mREner2 = new MREner2();
        MMyHome1 mMyHome1 = new MMyHome1();
        MRivHome1 mRivHome1 = new MRivHome1();
        //技能
        Attack attack = new Attack();
        Move move = new Move();

        HardHit hardHit = new HardHit();
        StrikeWeak strikeWeak = new StrikeWeak();
        SuperHit superHit = new SuperHit();
        Imitate imitate = new Imitate();
        Suck suck = new Suck();
        HuntGiant huntGiant = new HuntGiant();
        CombHit combAttack = new CombHit();
        Sacrifice sacrifice = new Sacrifice();
        Demolition demolition = new Demolition();
        Judge judge = new Judge();
        Kill kill = new Kill();
        DesHardHit desHardHit = new DesHardHit();
        Suppress suppress = new Suppress();

        Shoot r2Attack = new Shoot();
        Snipe shoot = new Snipe();
        MagicArrow magicArrow = new MagicArrow();
        GetArrow getArrow = new GetArrow();
        Implosion implosion = new Implosion();
        DeathInform deathInform = new DeathInform();
        RuinCity ruinCity = new RuinCity();
        Cannon cannon = new Cannon();
        DesShoot desShoot = new DesShoot();
        MassDistortion massDistortion = new MassDistortion();
        FireRain fireRain = new FireRain();
        Armageddon armageddon = new Armageddon();
        DoomShine doomShine = new DoomShine();

        DashAttack dashAttack = new DashAttack();
        LineAttack lineAttack = new LineAttack();
        Stab stab = new Stab();
        AhrimanLaser ahrimanLaser = new AhrimanLaser();
        Cross cross = new Cross();
        Explode explode = new Explode();
        CircleSlash circleSlash = new CircleSlash();
        CircleCombat circleCombat = new CircleCombat();

        Cure cure = new Cure();
        Regenerate regenerate = new Regenerate();
        Reborn reborn = new Reborn();
        Cheer cheer = new Cheer();

        Contribute contribute = new Contribute();
        Steal steal = new Steal();
        Absorb absorb = new Absorb();
        ArcaneAbsorb arcaneAbsorb = new ArcaneAbsorb();

        Dispel stateClear = new Dispel();
        Clear clear = new Clear();
        Purify purify = new Purify();
        Barrier barrier = new Barrier();
        DisSkill disSkill = new DisSkill();
        DisMove disMove = new DisMove();
        DisAttack disAttack = new DisAttack();
        ShockSpell shockSpell = new ShockSpell();
        Empoison empoison = new Empoison();
        Unbodied unbodied = new Unbodied();
        Entangle entangle = new Entangle();
        DazeAttack dazeAttack = new DazeAttack();
        CripAttack cripAttack = new CripAttack();
        ShockAttack shockAttack = new ShockAttack();
        HighSpeed highSpeed = new HighSpeed();
        Hasten hasten = new Hasten();
        Strong strong = new Strong();
        Defend defend = new Defend();
        Protect protect = new Protect();
        Train train = new Train();
        Secure secure = new Secure();

        Attract attract = new Attract();
        Tempt tempt = new Tempt();
        Repulsion repulsion = new Repulsion();

        MoreMove moreMove = new MoreMove();
        FriendTransf friendTransf = new FriendTransf();
        HateTransf hateTransf = new HateTransf();
        Teleport teleport = new Teleport();

        Fusion fusion = new Fusion();
        EvocateI evocateI = new EvocateI();
        EvocateII evocateII = new EvocateII();
        EvocateIII evocateIII = new EvocateIII();
        DoomRitual doomRitual = new DoomRitual();
        SwallowTime swallowTime = new SwallowTime();

        OHardHit oHardHit = new OHardHit();
        OMoreMove oMoreMove = new OMoreMove();
        OShoot oShoot = new OShoot();
        OMagicArrow oMagicArrow = new OMagicArrow();
        OFusion oFusion = new OFusion();

        //状态
        NullEffect nullEffect = new NullEffect();
        NoAttackEffect noAttackEffect = new NoAttackEffect();
        NoSkillEffect noSkillEffect = new NoSkillEffect();
        NoMoveEffect noMoveEffect = new NoMoveEffect();
        PhantomEffect phantomEffect = new PhantomEffect();
        BarrierEffect barrierEffect = new BarrierEffect();
        PureEffect pureEffect = new PureEffect();
        DetentionEffect detentionEffect = new DetentionEffect();
        DazeEffect dazeEffect = new DazeEffect();
        SpeedUpEffect speedUpEffect = new SpeedUpEffect();
        DamageUpEffect damageUpEffect = new DamageUpEffect();
        ArmourEffect armourEffect = new ArmourEffect();
        SecureEffect secureEffect = new SecureEffect();
        ShockEffect shockEffect = new ShockEffect();
        ToxicEffect toxicEffect = new ToxicEffect();
        //物品
        PotionS potionS = new PotionS();
        PotionM potionM = new PotionM();
        PotionL potionL = new PotionL();
        PotionRe potionRe = new PotionRe();
        WindScroll windScroll = new WindScroll();
        Sword sword = new Sword();
        Boot boot = new Boot();
        HeavyArmor heavyArmor = new HeavyArmor();
        LightArmor lightArmor = new LightArmor();
        CurseBlade curseBlade = new CurseBlade();
        Shield shield = new Shield();
        Bow bow = new Bow();
        Hammer hammer = new Hammer();
        MagicStaff magicStaff = new MagicStaff();
        FusionBook fusionBook = new FusionBook();
        PureAmulet pureAmulet = new PureAmulet();
        FirmSword firmSword = new FirmSword();
        SuckDagger suckDagger = new SuckDagger();
        GhoulBlade ghoulBlade = new GhoulBlade();
        EnegyGear enegyGear = new EnegyGear();
        NecroStaff necroStaff = new NecroStaff();
        KingLance kingLance = new KingLance();

        TopPotion topPotion = new TopPotion();
        VitalArmor vitalArmor = new VitalArmor();
        PlateArmor plateArmor = new PlateArmor();
        HolySword holySword = new HolySword();
        HolyShield holyShield = new HolyShield();
        MagicShield magicShield = new MagicShield();
        BlessAmulet blessAmulet = new BlessAmulet();
        ThundStaff thundStaff = new ThundStaff();
        HeroSword heroSword = new HeroSword();
        VampBlade vampBlade = new VampBlade();
        EnergyBoot energyBoot = new EnergyBoot();
        DeathBlade deathBlade = new DeathBlade();
        GreatBow greatBow = new GreatBow();
        AresBook aresBook = new AresBook();
    }
    private static void LoadConfig()
    {
        if(PlayerPrefs.GetInt("bloOthNa", 0)==0)
        {
            GameConfig.bloOthNa = false;
        }
        else
        {
            GameConfig.bloOthNa = true;
        }
        if (PlayerPrefs.GetInt("bloMyNa", 0) == 0)
        {
            GameConfig.bloMyNa = false;
        }
        else
        {
            GameConfig.bloMyNa = true;
        }
        if (PlayerPrefs.GetInt("bloRmNa", 0) == 0)
        {
            GameConfig.bloRmNa = false;
        }
        else
        {
            GameConfig.bloRmNa = true;
        }
    }
    private static void OnSceLoaded(Scene sce,LoadSceneMode mode)
    {
        hover.gameObject.SetActive(false);
        SetLastSceName(sce.name);
        LangManager.SetUI();
    }
    public static void EnterDuel()
    {
        if (My.ident == Identity.Duelist)
        {
            HcncAnim.Anim();
        }
        else
        {
            SceneManager.LoadScene("duel");
        }
    }
    public static void Recon()
    {
        if (reconCoroutine != null)
        {
            instance.StopCoroutine(reconCoroutine);
        }
        if (My.duelMode==DuelMode.Room)
        {
            reconCoroutine = instance.StartCoroutine(instance.ReconRoom()); 
        }
        else
        {
            reconCoroutine = instance.StartCoroutine(instance.ReconMatch()); 
        }
    }
    public static void StopRecon()
    {
        if (reconCoroutine == null)
        {
            NetManager.AddPrint("reconCor is null");
            return; 
        }
        instance.StopCoroutine(reconCoroutine);
    }
    public IEnumerator ReconRoom()//steam断线重连。房间模式
    {
        int count = 3;//重试次数
        while (true)
        {
            Player opp=null;
            string idStr;
            ulong id2=0;//用于判断对手是否还在等待自己
            try
            {
                opp = P2PManager.playerDic[My.oppID];
                idStr = SteamMatchmaking.GetLobbyMemberData((CSteamID)P2PManager.curLobID, (CSteamID)My.oppID, "oppID");
                id2 = ulong.Parse(idStr);
            }
            catch
            { }
            if (P2PManager.curLobID == 0)//如果还未重进房间
            {
                int res = SteamLobPan.TryBackToLob();
                if (res == -1)//若原房间消失
                {
                    waitPan.gameObject.SetActive(false);
                    SceneManager.LoadScene("mainMenu");
                    yield break;
                }
            }
            else if (opp == null)//如果找不到之前的对手
            {
                if (count > 0)//可能是Player还没同步，重试一下
                {
                    int memberCount = SteamMatchmaking.GetNumLobbyMembers((CSteamID)P2PManager.curLobID);
                    for (int i = 0; i < memberCount; i++)//预填充playersDic
                    {
                        CSteamID csID = SteamMatchmaking.GetLobbyMemberByIndex((CSteamID)P2PManager.curLobID, i);
                        if (My.id == csID.m_SteamID)
                        { continue; }
                        Player p = new Player();
                        p.name = SteamFriends.GetFriendPersonaName(csID);
                        p.id = csID.m_SteamID;
                        P2PManager.AddPlayer(p);
                    }
                    MsgPlayer msgPlayer = new MsgPlayer();
                    P2PManager.SafeSend(msgPlayer);
                    count--;
                }
                else//之前的对手大概率是离开了
                {
                    waitPan.gameObject.SetActive(false);
                    SceneManager.LoadScene("room");
                    NetManager.AddPrint("opp not exist");
                    yield break;
                }
            }
            else if(id2 != My.id)//对手没下线但没有等自己
            {
                waitPan.gameObject.SetActive(false);
                SceneManager.LoadScene("room");
                NetManager.AddPrint("opp not waiting");
                yield break;
            }
            else
            {
                MsgRecon recon = new MsgRecon();
                P2PManager.SafeSend(recon, My.oppID);
            }
            yield return new WaitForSeconds(5);
        }
    }
    public IEnumerator ReconMatch()//steam断线重连。匹配模式
    {
        int count = 3;//重试次数
        while (true)
        {
            Player opp = null;
            string idStr;
            ulong id2 = 0;//用于判断对手是否还在等待自己
            try
            {
                opp = P2PManager.playerDic[My.oppID];
                idStr = SteamMatchmaking.GetLobbyData((CSteamID)P2PManager.oldLobID, "oppID");
                id2 = ulong.Parse(idStr);//对手等待的人的ID
            }
            catch
            { }
            if (P2PManager.curLobID == 0)//如果还未重进房间
            {
                int res = SteamLobPan.TryBackToLob();
                if (res == -1)//若原房间消失
                {
                    waitPan.gameObject.SetActive(false);
                    SceneManager.LoadScene("mainMenu");
                    yield break;
                }
            }
            else if (id2 != My.id)//对手没下线但没有等自己，这里往上移是不是更好？或者并到TryBackToLob里
            {
                if (count > 0)
                {
                    count--;
                }
                else
                {
                    waitPan.gameObject.SetActive(false);
                    SceneManager.LoadScene("mainMenu");
                    NetManager.AddPrint("opp not waiting");
                    yield break;
                }
            }
            else if (opp == null)//如果找不到之前的对手
            {
                if (count > 0)//可能是Player还没同步，重试一下
                {
                    for (int i = 0; i < 2; i++)//预填充playersDic
                    {
                        CSteamID csID = SteamMatchmaking.GetLobbyMemberByIndex((CSteamID)P2PManager.curLobID, i);
                        if (My.id == csID.m_SteamID)
                        {
                            continue; 
                        }
                        Player p = new Player();
                        p.name = SteamFriends.GetFriendPersonaName(csID);
                        p.id = csID.m_SteamID;
                        P2PManager.AddPlayer(p);
                    }
                    int score = 0;
                    int winStreak = 0;
                    if (My.duelMode == DuelMode.Casual)
                    {
                        score = My.Score;
                        winStreak = My.WinStreak;
                    }
                    else//若是排位模式，就赋值排位分
                    { }
                    MsgPlayer msgPlayer = new MsgPlayer();
                    msgPlayer.player.score = score;
                    msgPlayer.player.winStreak = winStreak;
                    P2PManager.SafeSend(msgPlayer, My.oppID);
                    count--;
                }
                else//之前的对手大概率是离开了
                {
                    waitPan.gameObject.SetActive(false);
                    SceneManager.LoadScene("mainMenu");
                    NetManager.AddPrint("opp not exist");
                    yield break;
                }
            }
            else
            {
                MsgRecon recon = new MsgRecon();
                P2PManager.SafeSend(recon, My.oppID);
            }
            yield return new WaitForSeconds(5);
        }
    }
    public static void SetDfCursor()//恢复默认光标
    {
        instance.spCursor.gameObject.SetActive(false);
        instance.StopCoroutine("CursorRotate");
        Cursor.visible = true;
        Cursor.SetCursor(instance.cursor1, Vector2.zero, CursorMode.Auto);
    }
    public static void SetSkCursor()//准备使用skill/Hskill时光标变化
    {
        Cursor.visible = false;
        instance.spCursor.gameObject.SetActive(true);
        instance.spCursor.ima.color = Color.magenta;
        instance.StartCoroutine("CursorRotate", DuelManager.selectMonster.transform.position);
    }
    public static void SetAtkCursor()//准备攻击时光标变化
    {
        Cursor.visible = false;
        instance.spCursor.gameObject.SetActive(true);
        instance.spCursor.ima.color = Color.red;
        instance.StartCoroutine("CursorRotate", DuelManager.selectMonster.transform.position);
    }
    public static void SetMvCursor()
    {
        Cursor.visible = false;
        instance.spCursor.gameObject.SetActive(true);
        instance.spCursor.ima.color = Color.cyan;
        instance.StartCoroutine("CursorRotate", DuelManager.selectMonster.transform.position);
    }
    public static void SetImCursor()
    {
        Cursor.visible = false;
        instance.spCursor.gameObject.SetActive(true);
        instance.spCursor.ima.color = Color.yellow;
        instance.StartCoroutine("CursorRotate", DuelManager.MyHome.transform.position);
    }
    public IEnumerator CursorRotate(Vector3 sourcePos)
    {
        while (true)
        {
            int origRot = 90;//原本的角度
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            Vector3 direction = mousePos - sourcePos;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float finalAngle = angle - origRot;
            instance.spCursor.ima.rectTransform.rotation = Quaternion.Euler(0, 0, finalAngle);
            yield return null;
        }
    }
}
