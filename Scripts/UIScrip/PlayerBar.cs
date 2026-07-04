using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerBar : MonoBehaviour
{
    public static float joinTime;//防止短时间内多次join
    public Text nameText;//名字
    public Text scoreText;//分数
    public Button kickBtn;//踢出
    public Button joinBtn;//加入
    public Button lookBtn;//旁观
    public Image lockIma;
    public Image stateIma;
    public Player player;

    private void Awake()
    {
        nameText = transform.Find("Name").GetComponent<Text>();
        scoreText = transform.Find("Score").GetComponent<Text>();
        kickBtn = transform.Find("Kick").GetComponent<Button>();
        joinBtn = transform.Find("Join").GetComponent<Button>();
        lookBtn = transform.Find("LookBy").GetComponent<Button>();
        lockIma = transform.Find("LockIma").GetComponent<Image>();
        stateIma = transform.Find("StateIma").GetComponent<Image>();
        joinBtn.onClick.AddListener(OnJoinClick);
        kickBtn.onClick.AddListener(OnKickClick);
        lookBtn.onClick.AddListener(OnLookClick);
        joinBtn.gameObject.AddPointEnter(EnterJoinBtn);
        joinBtn.gameObject.AddPointExit(ExitJoinBtn);
        lockIma.gameObject.SetActive(false);
        stateIma.gameObject.SetActive(false);
    }
    public void OnJoinClick()//加入对战
    {
        if(My.State==PlayState.Wait)
        {
            GameManager.expPanel1.Warn("解除待战提示A".Trans());
            return;
        }
        if (My.selGroup == Group.NoGroup || My.selAsName == null || My.selHS == HomeSkill.Null)
        {
            GameManager.expPanel1.Warn("需要先设定好阵容才能加入".Trans());
            return;
        }
        if (Time.time - joinTime < 7)
        {
            GameManager.expPanel1.Warn("操作太频繁".Trans());
            return;
        }
        if (player.password != "")//如果该玩家的密码不为空则先弹出输入框
        {
            RoomManager.instance.passInput.gameObject.SetActive(true);
            RoomManager.instance.passInput.confirmBtn.onClick.RemoveAllListeners();
            RoomManager.instance.passInput.confirmBtn.onClick.AddListener(OnPassConfirm);
            return;
        }
        joinTime = Time.time;
        if (NetManager.isServer)
        {
            foreach (ClientState cs in ServerManager.clients.Values)
            {
                if (player.id == cs.player.id)
                {
                    DuelConfig.turnTime = cs.player.turnTime;
                    DuelConfig.startEnergy = cs.player.startEnergy;
                    DuelConfig.startCash = cs.player.startCash;
                    DuelConfig.exHomeHP = cs.player.exHomeHP;
                    int firstPos = Random.Range(1, 3);
                    MsgDuel msgDuel = new MsgDuel { firstPosition = firstPos };
                    List<Item> radList = GameManager.RandomItem();
                    msgDuel.targetID = cs.player.id;
                    msgDuel.randomList = radList;
                    msgDuel.position = 2;
                    ServerManager.Send(cs, msgDuel);
                    My.ident = Identity.Duelist;
                    My.pos = 1;
                    My.firstPosition = firstPos;
                    My.oppID = player.id;
                    My.oppScore = cs.player.score;
                    My.newSpect = false;
                    GameManager.InitMarket(msgDuel.randomList);
                    My.MyGroup = My.selGroup;
                    My.MyHomeSki = My.selHS;
                    My.MyAsName = My.selAsName;
                    break;
                }
            }
        }
        else if (NetManager.isClient|| P2PManager.curLobID != 0)
        {
            Player tPlayer = NetManager.PlayerDic[player.id];
            DuelConfig.turnTime = tPlayer.turnTime;
            DuelConfig.startEnergy = tPlayer.startEnergy;
            DuelConfig.startCash = tPlayer.startCash;
            DuelConfig.exHomeHP = tPlayer.exHomeHP;
            MsgJoin msgJoin = new MsgJoin { targetID = player.id };
            GameManager.SendMsg(msgJoin, player.id);
        }
    }
    public void OnKickClick()//踢人
    {
        MsgMail mailK = new MsgMail { message = "you are kicked", act = HostAct.Kick };
        MsgMail mailN = new MsgMail { message = player.name + "is kicked" };
        if (NetManager.isServer)
        {
            foreach (ClientState cs in ServerManager.clients.Values)
            {
                if (player.id == cs.player.id)
                {
                    ServerManager.Send(cs, mailK);
                }
                else
                {
                    ServerManager.Send(cs, mailN);
                }
            }
        }
        else if (P2PManager.IsHost())
        {
            P2PManager.SafeSend(mailK, player.id);
            List<ulong> ids = new List<ulong>(P2PManager.playerDic.Keys);//使用List防止操作过程中Dic出现变化
            for (int i = ids.Count - 1; i >= 0; i--)
            {
                if(ids[i]!=player.id)
                { P2PManager.SafeSend(mailN, ids[i]); }
            }
        }
    }
    public void OnLookClick()
    {
        if (My.State == PlayState.Wait)
        {
            GameManager.expPanel1.Warn("解除待战提示B".Trans());
            return;
        }
        My.actorID1 = player.id;
        My.ident = Identity.Spectator;
        MsgLook msgLook = new MsgLook { targetID = player.id };
        GameManager.SendMsg(msgLook, player.id);
        SceneManager.LoadScene("duel");
    }
    public void OnPassConfirm()//点击密码框的确认按钮时
    {
        if (Time.time - joinTime < 7)
        {
            GameManager.expPanel1.Warn("操作太频繁".Trans());
            return;
        }
        if (RoomManager.instance.passInput.inputField.text==player.password)//密码正确
        {
            joinTime = Time.time;
            if (NetManager.isServer)
            {
                foreach (ClientState cs in ServerManager.clients.Values)
                {
                    if (player.id == cs.player.id)
                    {
                        DuelConfig.turnTime = cs.player.turnTime;
                        DuelConfig.startEnergy = cs.player.startEnergy;
                        DuelConfig.startCash = cs.player.startCash;
                        DuelConfig.exHomeHP = cs.player.exHomeHP;
                        int firstPos = Random.Range(1, 3);
                        MsgDuel msgDuel = new MsgDuel { firstPosition = firstPos };
                        List<Item> radList = GameManager.RandomItem();
                        msgDuel.targetID = cs.player.id;
                        msgDuel.randomList = radList;
                        msgDuel.position = 2;
                        ServerManager.Send(cs, msgDuel);
                        My.ident = Identity.Duelist;
                        My.pos = 1;
                        My.firstPosition = firstPos;
                        My.oppID = player.id;
                        My.oppScore = cs.player.score;
                        My.newSpect = false;
                        GameManager.InitMarket(msgDuel.randomList);
                        My.MyGroup = My.selGroup;
                        My.MyHomeSki = My.selHS;
                        My.MyAsName = My.selAsName;
                        break;
                    }
                }
            }
            else if (NetManager.isClient || P2PManager.curLobID != 0)
            {
                Player tPlayer = NetManager.PlayerDic[player.id];
                DuelConfig.turnTime = tPlayer.turnTime;
                DuelConfig.startEnergy = tPlayer.startEnergy;
                DuelConfig.startCash = tPlayer.startCash;
                DuelConfig.exHomeHP = tPlayer.exHomeHP;
                MsgJoin msgJoin = new MsgJoin { targetID = player.id };
                GameManager.SendMsg(msgJoin, player.id);
            }
        }
        else//密码错误
        {
            RoomManager.instance.passInput.gameObject.SetActive(false);
            GameManager.expPanel1.Warn("密码错误".Trans());
        }
    }
    public void SetPlayer(Player p)
    {
        player = p;
        nameText.text = p.name.FiltName(GameConfig.bloOthNa);
        scoreText.text = "分数".Trans() + p.score.ToString();
        joinBtn.gameObject.SetActive(false);
        kickBtn.gameObject.SetActive(false);
        lookBtn.gameObject.SetActive(false);
        lockIma.gameObject.SetActive(false);
        if (p.state == PlayState.Wait && p.password != "")//判断是否需要激活上锁图案
        {
            lockIma.gameObject.SetActive(true);
        }
        stateIma.gameObject.SetActive(true);
        stateIma.sprite = GameManager.instance.defStSprite;
        if (NetManager.isServer||P2PManager.IsHost())
        {
            kickBtn.gameObject.SetActive(true);
            switch (p.state)
            {
                case PlayState.Wait: joinBtn.gameObject.SetActive(true); break;
                case PlayState.Duel:
                    lookBtn.gameObject.SetActive(true);
                    kickBtn.gameObject.SetActive(false);//正在决斗时不能T出
                    stateIma.sprite = GameManager.instance.duelStSprite;
                    break;
                case PlayState.LookBy:
                    stateIma.sprite = GameManager.instance.lookStSprite;
                    break;
                case PlayState.Loading: break;
            }
        }
        else
        {
            switch (p.state)
            {
                case PlayState.Wait: joinBtn.gameObject.SetActive(true); break;
                case PlayState.Duel: 
                    lookBtn.gameObject.SetActive(true);
                    stateIma.sprite = GameManager.instance.duelStSprite;
                    break;
                case PlayState.LookBy:
                    stateIma.sprite = GameManager.instance.lookStSprite; 
                    break;
                case PlayState.Loading: break;
            }
        }
    }
    public void ClearPlayer()
    {
        player = null; 
        nameText.text = "";
        scoreText.text = "";
        kickBtn.gameObject.SetActive(false);
        joinBtn.gameObject.SetActive(false);
        lookBtn.gameObject.SetActive(false);
        lockIma.gameObject.SetActive(false);
        stateIma.gameObject.SetActive(false);
    }
    private void EnterJoinBtn(BaseEventData bed)
    {
        if (player != null && player.state == PlayState.Wait)
        {
            string str = string.Format("待战信息模板A".Trans(), player.turnTime, player.startEnergy, player.startCash, player.exHomeHP);
            GameManager.hover.Display(str, transform);
        }
    }
    private void ExitJoinBtn(BaseEventData bed)
    {
        GameManager.hover.gameObject.SetActive(false);
    }
}
