using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RConfigPan : MonoBehaviour//Room场景下的设置面板
{
    private ToggleB stateTB;//待战
    private Button wConfigBtn;//打开待战设置
    public static Button selBtn;//进入选择界面
    public static Button upListBtn;//刷新玩家列表
    public static Button chatWindBtn;//开关聊天窗口
    public static Button myInfoBtn;//开关自己的信息
    public static Button stIdBtn;//用于显示steam房间ID的图标
    public static float tbTime;//上次点击待战按钮的时间

    private void Awake()
    {
        stateTB= transform.Find("Standby").GetComponent<ToggleB>();
        selBtn = transform.Find("ToSelect").GetComponent<Button>();
        upListBtn = transform.Find("UpdateNames").GetComponent<Button>();
        chatWindBtn = transform.Find("ChatWind").GetComponent<Button>();
        myInfoBtn = transform.Find("MyInfoBtn").GetComponent<Button>();
        wConfigBtn = transform.Find("ToWC").GetComponent<Button>();
        stIdBtn = transform.Find("SteamIdBtn").GetComponent<Button>();
        upListBtn.onClick.AddListener(GameManager.instance.SetPlayers);
        selBtn.onClick.AddListener(OnSelectClick);
        chatWindBtn.onClick.AddListener(OnChatWind);
        myInfoBtn.onClick.AddListener(OnMyInfoBtn);
        wConfigBtn.onClick.AddListener(OnWConfig);
        stIdBtn.onClick.AddListener(OnStIdBtn);
        stateTB.act = OnStateTB;
        stateTB.check = CheckMouse;
        tbTime = -5;
        if (P2PManager.curLobID == 0)//如果不在steam房间里
        { stIdBtn.gameObject.SetActive(false); }
    }

    private void OnStateTB(bool isReady)
    {
        tbTime = Time.time;
        if(isReady)//如果变为准备状态,禁用其他所有UI
        {
            foreach (var playerBar in RoomManager.playerBars)//待战时不能加入和旁观
            {
                playerBar.joinBtn.interactable = false;
                playerBar.lookBtn.interactable = false;
            }
            DuelConfig.turnTime = WConfig.time;
            DuelConfig.startEnergy = WConfig.ener;
            DuelConfig.startCash = WConfig.cash;
            DuelConfig.exHomeHP = WConfig.exHP;
            wConfigBtn.interactable = false;
            selBtn.interactable = false;
            My.State = PlayState.Wait;
        }
        else//如果变为空闲状态，启用UI
        {
            foreach (var playerBar in RoomManager.playerBars)
            {
                playerBar.joinBtn.interactable = true;
                playerBar.lookBtn.interactable = true;
            }
            wConfigBtn.interactable = true;
            selBtn.interactable = true;
            My.State = PlayState.Idle;
        }
    }
    bool CheckMouse(bool value)//判断TB是否可以点击
    {
        float interval = 5;
        if (value == false)
        {
            if (My.selGroup == Group.NoGroup || My.selAsName == null || My.selHS == HomeSkill.Null)
            {
                GameManager.expPanel1.Warn("设定阵容提示".Trans());
                return false;
            }
        }
        if (Time.time - tbTime < interval)
        {
            GameManager.expPanel1.Warn("操作太频繁".Trans());
            return false;
        }
        else
        { return true; }
    }
    private static void OnSelectClick()
    {
        if (My.State == PlayState.Wait)
        { GameManager.expPanel1.Warn("待战时不能更改阵容".Trans()); return; }
        SceneManager.LoadScene("select");
    }
    private static void OnChatWind()
    {
        RoomManager.chatPan.SetActive(!RoomManager.chatPan.activeInHierarchy);
        RoomManager.openChatPan = RoomManager.chatPan.activeInHierarchy;
    }
    private static void OnWConfig()
    {
        if (My.State == PlayState.Wait)
        { GameManager.expPanel1.Warn("待战时不能更改设置".Trans()); return; }
        RoomManager.instance.wConfig.gameObject.SetActive(true);
    }
    private static void OnMyInfoBtn()
    {
        RoomManager.instance.myInfoPan.SetActive(!RoomManager.instance.myInfoPan.activeInHierarchy);
    }
    private static void OnStIdBtn()
    {
        Tool.CopyText(P2PManager.curLobID.ToString());
        GameManager.expPanel1.Warn("已复制房间ID:".Trans()+ P2PManager.curLobID);
    }
}
