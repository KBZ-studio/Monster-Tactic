using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using UnityEngine.UI;

public class SrhLobPan : MonoBehaviour
{
    private static InputField roomID;//房间ID
    private static Button joinBtn;//确定按钮
    private static Button closeBtn;

    private void Awake()
    {
        roomID = transform.Find("RoomID").GetComponent<InputField>();
        joinBtn = transform.Find("Join").GetComponent<Button>();
        closeBtn = transform.Find("Close").GetComponent<Button>();
        joinBtn.onClick.AddListener(OnJoinBtn);
        closeBtn.onClick.AddListener(OnCloseBtn);
    }
    private void OnJoinBtn()
    {
        if(string.IsNullOrEmpty(roomID.text))
        { return; }
        ulong idNum = ulong.Parse(roomID.text);
        CSteamID csID = (CSteamID)idNum;
        if(!csID.IsValid())
        {
            GameManager.expPanel1.Warn("该房间不存在".Trans());
            return;
        }
        //这个位置无法判断房间人数是否已满，来不及
        SteamMatchmaking.JoinLobby(csID);
    }
    private void OnCloseBtn()
    {
        gameObject.SetActive(false);
    }
}
