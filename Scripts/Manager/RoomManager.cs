using Steamworks;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    public static RoomManager instance;
    public static GameObject playerBarPref;
    public static List<PlayerBar> playerBars;
    public static GameObject playersPan;
    public static GameObject chatPan;
    public GameObject myInfoPan;
    public static Text myName;
    public static Text roomName;
    public static Text chatText;//聊天消息
    public static Text scoreText;
    public static InputField chatInput;//聊天输入框
    public static Button sendBtn;//发送聊天
    public static Button endNetBtn;//关闭端口
    public static RConfigPan configPan;//设置界面
    public  WConfig wConfig;
    public PassInput passInput;
    public static float chatTime;//上次发送聊天的时间
    public static bool openChatPan=true;

    private void Awake()
    {
        instance = this;
        chatText = GameObject.Find("ChatText").GetComponent<Text>();
        chatInput = GameObject.Find("NewChat").GetComponent<InputField>();
        sendBtn = GameObject.Find("Send").GetComponent<Button>();
        endNetBtn = GameObject.Find("Close").GetComponent<Button>();
        myName = GameObject.Find("MyName").GetComponent<Text>();
        scoreText = GameObject.Find("MyScore").GetComponent<Text>();
        roomName = GameObject.Find("RoomName").GetComponent<Text>();
        playersPan = GameObject.Find("List/Players");
        chatPan = GameObject.Find("ChatPan");
        configPan= GameObject.Find("Config").GetComponent<RConfigPan>();
        playerBarPref = Resources.Load<GameObject>("Prefabs/PlayerBar");
        playerBars = new List<PlayerBar>();
        myName.text = My.name.FiltName(GameConfig.bloMyNa);
        roomName.text = My.roomName.FiltName(GameConfig.bloRmNa);
        scoreText.text = "分数".Trans() + My.Score.ToString();
        chatTime = Time.time - 8;
        chatPan.SetActive(openChatPan);
        sendBtn.onClick.AddListener(OnSendChatClick);

        for (int i = 0; i < NetManager.MaxGuest; i++)
        {
            GameObject barObj = Instantiate(playerBarPref);
            barObj.transform.SetParent(playersPan.transform);
            PlayerBar playerBar = barObj.GetComponent<PlayerBar>();
            playerBar.ClearPlayer();
            playerBars.Add(playerBar);
        }
        if (GameManager.isServerSec)
        {
            endNetBtn.onClick.AddListener(SOnCloseClick);

            if(GameManager.GetLastSceName() != "mainMenu")//对战结束后重新同步playerBar
            {
                int i = 0;
                foreach (var client in ServerManager.clients.Values)
                {
                    playerBars[i].SetPlayer(client.player);
                    i++;
                }
            }
        }
        else if(GameManager.isClientSec)
        {
            endNetBtn.onClick.AddListener(COnCloseClick);
            if (GameManager.GetLastSceName() == "mainMenu")
            {
                MsgPlayer msgPlayer = new MsgPlayer();
                ClientManager.Send(msgPlayer);
            }
            else
            {
                int i = 0;
                foreach (var player in ClientManager.playerDic.Values)
                {
                    playerBars[i].SetPlayer(player);
                    i++;
                }
            }
        }
        else if(P2PManager.curLobID!=0)//如果是在steam房间里
        {
            SteamMatchmaking.SetLobbyMemberData((CSteamID)P2PManager.curLobID, "oppID", 0.ToString());
            endNetBtn.onClick.AddListener(POnCloseClick);
            if (GameManager.GetLastSceName() == "mainMenu")
            {
                MsgPlayer msgPlayer = new MsgPlayer();
                P2PManager.SafeSend(msgPlayer);
            }
            else
            {
                List<Player> players = new List<Player>(P2PManager.playerDic.Values);//使用List防止操作过程中Dic出现变化
                for (int i = 0; i < players.Count; i++)
                {
                    playerBars[i].SetPlayer(players[i]);
                }
            }
        }
        SoundManager.audioBGM.Stop();
    }
    private void Start()
    {
        My.oppID = 0;
        My.oppScore = -10;
        My.actorID1 = 0;
        My.actorID2 = 0;
        My.at1Pos = 0;
        My.ident = Identity.Null;
        My.duelMode = DuelMode.Room;
        My.group1 = Group.NoGroup;
        My.group2 = Group.NoGroup;
        My.homeSki1 = HomeSkill.Null;
        My.homeSki2 = HomeSkill.Null;
        My.asName1 = "";
        My.asName2 = "";
        My.pos1AI = false;
        My.pos2AI = false;
        My.State = PlayState.Idle;
        DuelManager.recMsgDic = new Dictionary<int, MsgBase>();
    }
    public static void SOnCloseClick()//关闭服务器
    {
        MsgMail mail = new MsgMail { message = "Server close" };
        foreach (ClientState c in ServerManager.clients.Values)
        {
            ServerManager.Send(c, mail);
        }
        ServerManager.toClose = true;
        GameManager.isServerSec = false;//这句疑似和GM里的重复了
        SceneManager.LoadScene("mainMenu");
    }
    public static void COnCloseClick()//断开连接
    {
        ClientManager.Close();
        GameManager.isClientSec = false;//这句疑似和GM里的重复了
    }
    public static void POnCloseClick()//在steam模式下关闭
    {
        P2PManager.SafeLeave();
        SceneManager.LoadScene("mainMenu");
    }
    private static void OnSendChatClick()
    {
        if (chatInput.text == "")
            return;
        if(!NetManager.CheckLength(chatInput.text,12))
        {
            GameManager.expPanel1.Warn("消息长度提示".Trans());
            return;
        }
        if(Time.time-chatTime<10)
        {
            GameManager.expPanel1.Warn("发言间隔太短".Trans());
            return;
        }
        chatTime = Time.time;
        chatText.text += chatInput.text + "\n";
        MsgChat msgChat = new MsgChat { message = chatInput.text };
        GameManager.SendMsg(msgChat);
        chatInput.text = null;
    }
    public static void OnSelectClick()
    {
        if(My.State==PlayState.Wait)
        { GameManager.expPanel1.Warn("待战时不能更改阵容".Trans());return; }
        SceneManager.LoadScene("select");
    }
}
