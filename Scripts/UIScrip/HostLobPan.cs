using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using UnityEngine.UI;

public class HostLobPan : MonoBehaviour
{
    private static InputField roomName;//房间名
    private static Dropdown modeDrd;//房间模式
    private static Slider peoSli;//玩家上限
    private static Button createBtn;//确定按钮
    private static Button closeBtn;
    public static ELobbyType hostMode;

    private void Awake()
    {
        roomName = transform.Find("RoomName").GetComponent<InputField>();
        modeDrd= transform.Find("ModeDrd/Dropdown").GetComponent<Dropdown>();
        peoSli= transform.Find("People/Slider").GetComponent<Slider>();
        createBtn = transform.Find("Create").GetComponent<Button>();
        closeBtn = transform.Find("Close").GetComponent<Button>();
        createBtn.onClick.AddListener(OnCreateBtn);
        closeBtn.onClick.AddListener(OnCloseBtn);
        for (int i = 0; i < modeDrd.options.Count; i++)
        {
            modeDrd.options[i].text = modeDrd.options[i].text.Trans();
        }
    }
    private void OnCreateBtn()
    {
        if (P2PManager.curLobID != 0)//防止重复点击
        { return; }
        if (!SteamManager.Initialized)//判断steam是否启动
        {
            GameManager.expPanel1.Warn("未检测到steam".Trans());
            return;
        }
        if (string.IsNullOrEmpty(roomName.text))
        {
            GameManager.expPanel1.Warn("房间名不能为空".Trans());
            return;
        }
        P2PManager.lobName = roomName.text;
        P2PManager.maxMember = (int)peoSli.value;
        My.roomName = P2PManager.lobName;
        switch (modeDrd.value)
        {
            case 0: hostMode = ELobbyType.k_ELobbyTypePublic; break;
            case 1: hostMode = ELobbyType.k_ELobbyTypeFriendsOnly; break;
        }
        SteamMatchmaking.CreateLobby(hostMode, P2PManager.maxMember);
    }
    private void OnCloseBtn()
    {
        gameObject.SetActive(false);
    }
}
