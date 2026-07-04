using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using Random = UnityEngine.Random;

public class SteamLobPan : MonoBehaviour
{
    public static SteamLobPan instance;
    public HostLobPan hostLobPan;
    public SrhLobPan srhLobPan;
    public static GameObject lobbiesPan;
    public static List<StLoBar> stLoBars;
    public static Button hostBtn;//建房按钮
    public static Button searchBtn;//找房按钮
    public static Button refBtn;//刷新按钮
    private static Scrollbar sbar;
    public static int maxLob = 20;//房间列表显示上限
    public static bool registered=false;//是否绑定过回调函数

    private static Callback<LobbyCreated_t> cbLobCreated;//建立房间的回调
    private static Callback<GameLobbyJoinRequested_t> cbJoinReq;//通过steam弹窗申请加入游戏时的回调
    private static Callback<LobbyEnter_t> cbLobEntered;//进入房间时的回调
    private static Callback<LobbyMatchList_t> cbLobList;//得到房间列表的回调
    private static Callback<LobbyDataUpdate_t> cbLobDataUpd;//得到单个房间信息的回调
    private static Callback<LobbyChatUpdate_t> cbLobChatUpd;//房间成员发生变动时的回调
    private static Callback<P2PSessionRequest_t> cbP2PRequest;//当收到其他人的P2P的连接请求
    private static Callback<SteamServersDisconnected_t> cbSteamDisconn;//与steam断开连接时的回调

    private void Awake()
    {
        instance = this;
        //获取引用
        stLoBars = new List<StLoBar>();
        lobbiesPan = GameObject.Find("List/Lobbies");
        hostBtn = transform.Find("Host").GetComponent<Button>();
        searchBtn = transform.Find("Search").GetComponent<Button>();
        refBtn = transform.Find("Ref").GetComponent<Button>();
        sbar = transform.Find("ListScroll").GetComponent<Scrollbar>();
        hostBtn.onClick.AddListener(OnHostClick);
        searchBtn.onClick.AddListener(OnSearchClick);
        refBtn.onClick.AddListener(OnRefClick);
        if (!registered)
        { RegistCb(); }
        for (int i = 0; i < maxLob; i++)//生成lobby条
        {
            GameObject barObj = Instantiate(MenuManager.stLoBarPref);
            barObj.transform.SetParent(lobbiesPan.transform);
            StLoBar loBar = barObj.transform.GetComponent<StLoBar>();
            loBar.ClearLobby();
            stLoBars.Add(loBar);
        }
    }
    private void OnEnable()
    {
        if(!SteamManager.Initialized)//判断steam是否启动
        {
            GameManager.expPanel1.Warn("未检测到steam".Trans());
            return;
        }
        My.duelMode = DuelMode.Room;
        //请求房间列表
        string modeStr = DuelMode.Room.ToString();
        SteamMatchmaking.AddRequestLobbyListStringFilter("mode", modeStr, ELobbyComparison.k_ELobbyComparisonEqual);//筛选mode为room的lob
        SteamMatchmaking.AddRequestLobbyListStringFilter("ver", GameManager.version.ToString(), ELobbyComparison.k_ELobbyComparisonEqual);
        SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
        SteamMatchmaking.AddRequestLobbyListResultCountFilter(maxLob);
        SteamMatchmaking.RequestLobbyList();
    }
    private static void OnHostClick()
    {
        instance.hostLobPan.gameObject.SetActive(true);
    }
    private static void OnSearchClick()
    {
        instance.srhLobPan.gameObject.SetActive(true);
    }
    private static void OnRefClick()
    {
        string modeStr = DuelMode.Room.ToString();
        SteamMatchmaking.AddRequestLobbyListStringFilter("mode", modeStr, ELobbyComparison.k_ELobbyComparisonEqual);//筛选mode为room的lob
        SteamMatchmaking.AddRequestLobbyListStringFilter("ver", GameManager.version.ToString(), ELobbyComparison.k_ELobbyComparisonEqual);
        SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
        SteamMatchmaking.AddRequestLobbyListResultCountFilter(maxLob);
        SteamMatchmaking.RequestLobbyList();
        sbar.value = 1;//滑块移到最上
    }
    private static void OnJoinRequest(GameLobbyJoinRequested_t callback)
    {
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }
    private static void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (My.duelMode == DuelMode.Room)
        { RoomLobCreated(callback); }
        else
        { MatchLobCreated(callback); }
    }
    private static void RoomLobCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK)
        {
            GameManager.expPanel1.Warn("创建失败".Trans());
            return;
        }
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "name", P2PManager.lobName);
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "ver", GameManager.version.ToString());
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "mode", My.duelMode.ToString());
        SceneManager.LoadScene("room");
    }
    private static void MatchLobCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK)
        {
            NetManager.AddPrint("MatchRoom creat fail");
            return;
        }
        int score = 0;
        if(My.duelMode==DuelMode.Casual)
        { score = My.Score; }
        else//若是排位模式，就赋值排位分
        { }
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "name", SteamFriends.GetPersonaName());
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "ver", GameManager.version.ToString());
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "mode", My.duelMode.ToString());
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "oppID", 0.ToString());
        SteamMatchmaking.SetLobbyData((CSteamID)callback.m_ulSteamIDLobby, "score", score.ToString());//以后可能要参考分数来决定匹配优先级
        //NetManager.AddPrintT("MLC");
        MatchPan.ownLobID = callback.m_ulSteamIDLobby;
    }
    private static void OnLobbyEntered(LobbyEnter_t callback)//不管是否是host只要进房都会触发
    {
        if (My.duelMode == DuelMode.Room)
        { RoomLobEntered(callback); }
        else
        { MatchLobEntered(callback); }
    }
    private static void RoomLobEntered(LobbyEnter_t callback)
    {
        if (callback.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
        {
            NetManager.AddPrint("LobbyEnter fail");
            return;
        }
        P2PManager.oldLobID = callback.m_ulSteamIDLobby;//备份lobbyID
        P2PManager.curLobID = callback.m_ulSteamIDLobby;//记录lobbyID
        My.name = SteamFriends.GetPersonaName();
        My.id = SteamUser.GetSteamID().m_SteamID;
        if (P2PManager.IsHost())
        {
            return;
        }
        P2PManager.lobName = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "name");
        P2PManager.maxMember = SteamMatchmaking.GetLobbyMemberLimit((CSteamID)P2PManager.curLobID);
        My.roomName = P2PManager.lobName;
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
        if (My.ident != Identity.Reconn)//正常进房
        { SceneManager.LoadScene("room"); }
        else//断线重连进房
        {
            SteamMatchmaking.SetLobbyMemberData((CSteamID)P2PManager.curLobID, "oppID", My.oppID.ToString());
            MsgPlayer msgPlayer = new MsgPlayer();
            P2PManager.SafeSend(msgPlayer);
        }
    }
    private static void MatchLobEntered(LobbyEnter_t callback)
    {
        if (callback.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
        {
            NetManager.AddPrint("MatchLobbyEnter fail");
            CSteamID csID = (CSteamID)MatchPan.ownLobID;
            if (csID.IsValid())
            {
                SteamMatchmaking.SetLobbyJoinable(csID, true);
            }
            MatchPan.StartMatching();
            return;
        }
        P2PManager.oldLobID = callback.m_ulSteamIDLobby;//备份lobbyID
        P2PManager.curLobID = callback.m_ulSteamIDLobby;//记录lobbyID
        //NetManager.AddPrint("MCcurLob" + P2PManager.curLobID.ToString());
        P2PManager.lobName = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "name");
        My.name = SteamFriends.GetPersonaName();
        My.id = SteamUser.GetSteamID().m_SteamID;
        if (P2PManager.IsHost())
        {
            return;
        }
        SteamMatchmaking.LeaveLobby((CSteamID)MatchPan.ownLobID);//离开自己创建的房间
        MatchPan.ownLobID = 0;
        P2PManager.maxMember = SteamMatchmaking.GetLobbyMemberLimit((CSteamID)P2PManager.curLobID);
        My.roomName = P2PManager.lobName;
        int score = 0;
        int winStreak = 0;
        if (My.duelMode == DuelMode.Casual)
        {
            score = My.Score;
            winStreak = My.WinStreak;
        }
        else//若是排位模式，就赋值排位分
        { }
        for (int i = 0; i < 2; i++)//预填充playersDic
        {
            CSteamID csID = SteamMatchmaking.GetLobbyMemberByIndex((CSteamID)P2PManager.curLobID, i);
            if (My.id == csID.m_SteamID)
            { continue; }
            //NetManager.AddPrintT("MLE guest");
            if (!P2PManager.playerDic.ContainsKey(csID.m_SteamID))
            {
                Player p = new Player();
                p.name = SteamFriends.GetFriendPersonaName(csID);
                p.id = csID.m_SteamID;
                P2PManager.AddPlayer(p);
            }
            MsgMatch msgMatchA = new MsgMatch();
            msgMatchA.targetID = csID.m_SteamID;
            msgMatchA.score = score;
            msgMatchA.winStreak = winStreak;
            P2PManager.SafeSend(msgMatchA, csID.m_SteamID);
        }
        if (My.ident == Identity.Reconn)//断线重连进房
        {
            SteamMatchmaking.SetLobbyMemberData((CSteamID)P2PManager.curLobID, "oppID", My.oppID.ToString());
            MsgPlayer msgPlayer = new MsgPlayer();
            msgPlayer.player.score = score;
            msgPlayer.player.winStreak = winStreak;
            P2PManager.SafeSend(msgPlayer);
        }
    }
    private static void OnGetLobbyData(LobbyDataUpdate_t result)//得到单个房间信息时的回调
    {
        if (My.duelMode == DuelMode.Room)
        { RoomGetLobData(result); }
        else
        { MatchGetLobData(result); }
    }
    private static void RoomGetLobData(LobbyDataUpdate_t result)
    {
        if (lobbiesPan == null)
            return;
        string name = SteamMatchmaking.GetLobbyData((CSteamID)result.m_ulSteamIDLobby, "name");
        int uNum = SteamMatchmaking.GetNumLobbyMembers((CSteamID)result.m_ulSteamIDLobby);
        int uLim = SteamMatchmaking.GetLobbyMemberLimit((CSteamID)result.m_ulSteamIDLobby);
        foreach (var bar in stLoBars)//根据获得的房间信息设置stLoBar
        {
            if (bar.lobbyID == (CSteamID)result.m_ulSteamIDLobby)//防止点了加入以后没跳场景导致重复生成
            { break; }
            if (bar.lobbyID == CSteamID.Nil)
            {
                bar.SetLobby((CSteamID)result.m_ulSteamIDLobby, name, uNum, uLim);
                break;
            }
        }
    }
    private static void MatchGetLobData(LobbyDataUpdate_t result)
    {
        //房间号比对不能直接用标识符筛选，有类型转换失败的风险，所以在此处比对
        if (P2PManager.curLobID != 0)
        {
            if (result.m_ulSteamIDLobby < P2PManager.curLobID)
            {
                MatchPan.lobIDs.Add(result.m_ulSteamIDLobby);
            }
        }
    }
    private static void OnGetLobbyList(LobbyMatchList_t result)
    {
        if (My.duelMode == DuelMode.Room)
        { RoomGetLobList(result); }
        else
        { MatchGetLobList(result); }
    }
    private static void RoomGetLobList(LobbyMatchList_t result)
    {
        if (lobbiesPan == null)
            return;
        foreach (var bar in stLoBars)//先将原来的Bar初始化
        {
            bar.ClearLobby();
        }
        for (int i = 0; i < result.m_nLobbiesMatching; i++)//获取List里每个房间的LobbyData
        {
            CSteamID lobbyID = SteamMatchmaking.GetLobbyByIndex(i);
            SteamMatchmaking.RequestLobbyData(lobbyID);
        }
    }
    private static void MatchGetLobList(LobbyMatchList_t result)
    {
        for (int i = 0; i < result.m_nLobbiesMatching; i++)//获取List里每个房间的LobbyData
        {
            CSteamID lobbyID = SteamMatchmaking.GetLobbyByIndex(i);
            SteamMatchmaking.RequestLobbyData(lobbyID);
        }
    }
    private static void OnLobbyChatUpdate(LobbyChatUpdate_t callback)//当Lob里有其他玩家发生变动时
    {
        if (My.duelMode == DuelMode.Room)
        { RoomLobChatUp(callback); }
        else
        { MatchLobChatUp(callback); }
    }
    private static void RoomLobChatUp(LobbyChatUpdate_t callback)
    {
        if (callback.m_ulSteamIDLobby != P2PManager.curLobID)
            return;
        ulong id = callback.m_ulSteamIDUserChanged;//发生变动的玩家的ID
        EChatMemberStateChange changeState = (EChatMemberStateChange)callback.m_rgfChatMemberStateChange;//变动类型

        if (changeState == EChatMemberStateChange.k_EChatMemberStateChangeLeft ||
            changeState == EChatMemberStateChange.k_EChatMemberStateChangeDisconnected)//如果有玩家离开或掉线
        {
            P2PManager.playerDic.Remove(id);
            if (id == My.oppID)//当退出的是自己正在对战的对手时
            {
                if (SceneManager.GetActiveScene().name == "duel" && DuelManager.gameResult == 100)
                {
                    DuelManager.exTime += 10;//等待对手的时间奖励
                    string desc = "steam断线模板B".Trans();
                    WaitPan wp = GameManager.CreatWaitPan(desc);
                    wp.AddLtn(OnQuitWtPanB);
                    DuelManager.Pause();
                }
                else if (DuelManager.gameResult == 100)//这里暂时没什么用
                {
                    GameManager.expPanel1.Warn("对手掉线".Trans());
                    SceneManager.LoadScene("room");
                }
            }
            else if (id == My.actorID1 || id == My.actorID2)//当旁观对象掉线时
            {
                DuelManager.GameOver(-2, delay: false);
            }
            if (SceneManager.GetActiveScene().name == "room")
            {
                foreach (var playerBar in RoomManager.playerBars)
                {
                    if (playerBar.player == null)
                        continue;
                    if (playerBar.player.id == id)
                    {
                        playerBar.ClearPlayer();
                        break;
                    }
                }
            }
        }
    }
    private static void MatchLobChatUp(LobbyChatUpdate_t callback)
    {
        if (callback.m_ulSteamIDLobby != P2PManager.curLobID)
            return;
        ulong id = callback.m_ulSteamIDUserChanged;//发生变动的玩家的ID
        CSteamID csID = (CSteamID)id;
        EChatMemberStateChange changeState = (EChatMemberStateChange)callback.m_rgfChatMemberStateChange;//变动类型
        if (changeState == EChatMemberStateChange.k_EChatMemberStateChangeEntered && id != My.id)//如果有玩家加入自己
        {
            SteamMatchmaking.SetLobbyJoinable((CSteamID)P2PManager.curLobID, false);
            MatchPan.StopMatching();
            //NetManager.AddPrint("MLCU");
            int score = 0;
            int winStreak = 0;
            if (My.duelMode == DuelMode.Casual)
            {
                score = My.Score;
                winStreak = My.WinStreak;
            }
            else//若是排位模式，就赋值排位分
            { }
            if (!P2PManager.playerDic.ContainsKey(id))
            {
                Player p = new Player();
                p.name = SteamFriends.GetFriendPersonaName(csID);
                p.id = csID.m_SteamID;
                P2PManager.AddPlayer(p);
            }
            MsgMatch msgMatchB = new MsgMatch();
            if (MatchPan.radList == null && SceneManager.GetActiveScene().name != "duel")
            {
                int firstPos = Random.Range(1, 3);
                My.pos = 1;
                My.firstPosition = firstPos;
                MatchPan.radList = GameManager.RandomItem();
                GameManager.InitMarket(MatchPan.radList);
            }
            msgMatchB.targetID = id;
            msgMatchB.position = 2;
            msgMatchB.firstPosition = My.firstPosition;
            msgMatchB.score = score;
            msgMatchB.winStreak = winStreak;
            msgMatchB.randomList = MatchPan.radList;
            P2PManager.SafeSend(msgMatchB, id);
        }
        else if (changeState == EChatMemberStateChange.k_EChatMemberStateChangeLeft ||
            changeState == EChatMemberStateChange.k_EChatMemberStateChangeDisconnected)//如果有玩家离开或掉线
        {
            P2PManager.playerDic.Remove(id);
            bool succ=SteamMatchmaking.SetLobbyJoinable((CSteamID)P2PManager.curLobID, true);
            if(!succ)
            { NetManager.AddPrint("SetLobbyJoinable fail"); }
            if (id == My.oppID)//当退出的是自己正在对战的对手时
            {
                if (SceneManager.GetActiveScene().name == "duel" && DuelManager.gameResult == 100)
                {
                    SteamMatchmaking.SetLobbyData((CSteamID)P2PManager.curLobID, "oppID", My.oppID.ToString());
                    DuelManager.exTime += 10;//等待对手的时间奖励
                    string desc = "steam断线模板B".Trans();
                    WaitPan wp = GameManager.CreatWaitPan(desc);
                    wp.AddLtn(OnQuitWtPanB);
                    DuelManager.Pause();
                }
            }
            else//当退出的是准备和自己对战的对手时
            {
                MatchPan.StartMatching();
            }
        }
    }
    private static void OnSteamDisconn(SteamServersDisconnected_t callback)
    {
        if (SceneManager.GetActiveScene().name == "duel" && DuelManager.gameResult == 100)//决斗中断线
        {
            P2PManager.Init();
            MatchPan.ownLobID = 0;
            string desc = "steam断线模板A".Trans();
            WaitPan wp=GameManager.CreatWaitPan(desc);
            wp.AddLtn(OnQuitWtPanA);
            GameManager.Recon();
            My.ident = Identity.Reconn;
            DuelManager.Pause();
        }
        else//非决斗状态断线
        {
            GameManager.expPanel1.Warn("与steam断开连接".Trans());
            if (SceneManager.GetActiveScene().name != "mainMenu")
            {
                SceneManager.LoadScene("mainMenu");
            }
        }
    }
    private static void OnP2PRequest(P2PSessionRequest_t request)
    {
        SteamNetworking.AcceptP2PSessionWithUser(request.m_steamIDRemote);
    }
    private static void OnQuitWtPanA()//取消自己的重连
    {
        GameManager.StopRecon();
        SceneManager.LoadScene("mainMenu");
    }
    private static void OnQuitWtPanB()//取消等待对手重连
    {
        if(My.duelMode==DuelMode.Room)
        {
            SteamMatchmaking.SetLobbyMemberData((CSteamID)P2PManager.curLobID, "oppID", 0.ToString());
        }
        else
        {
            SteamMatchmaking.SetLobbyData((CSteamID)P2PManager.curLobID, "oppID", 0.ToString());
        }
        DuelManager.GameOver(-2, delay: false);
    }
    public static int TryBackToLob()
    {
        if (P2PManager.curLobID != 0)
            return 2;//2代表已经在房间
        try
        {
            if (!SteamAPI.IsSteamRunning() || !SteamUser.BLoggedOn() || !SteamManager.Initialized)
            { return 0; }
            CSteamID csID = (CSteamID)P2PManager.oldLobID;
            if (!csID.IsValid())
            { return -1; }//-1代表房间不存在
            SteamMatchmaking.JoinLobby(csID);
            return 1;//1代表进房
        }
        catch { return 0; }
    }
    public static void CheckCloudQuota()//检查steam云空间，调试用
    {
        ulong totalBytes, availableBytes;
        SteamRemoteStorage.GetQuota(out totalBytes, out availableBytes);

        NetManager.AddPrint($"云存储: {availableBytes}/{totalBytes} bytes 可用");

        if (availableBytes < 1024) // 小于1KB
        {
            NetManager.AddPrint("云存储空间不足");
        }
    }
    public static void RegistCb()//绑定回调函数
    {
        cbLobCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        cbJoinReq = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequest);
        cbLobEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
        cbLobList = Callback<LobbyMatchList_t>.Create(OnGetLobbyList);
        cbLobDataUpd = Callback<LobbyDataUpdate_t>.Create(OnGetLobbyData);
        cbLobChatUpd = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdate);
        cbP2PRequest = Callback<P2PSessionRequest_t>.Create(OnP2PRequest);
        cbSteamDisconn = Callback<SteamServersDisconnected_t>.Create(OnSteamDisconn);
        registered = true;
    }
}
