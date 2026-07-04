using Steamworks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StLoBar : MonoBehaviour
{
    public CSteamID lobbyID;
    public string lobName;//房间名
    public Text lobNameTxt;
    public Text userNumTxt;//房间当前人数
    private Button joinBtn;//加入按钮

    private void Awake()
    {
        lobNameTxt=transform.Find("Name").GetComponent<Text>();
        userNumTxt= transform.Find("UserNum").GetComponent<Text>();
        joinBtn= transform.Find("Join").GetComponent<Button>();
        joinBtn.onClick.AddListener(OnJoinClick);
    }
    public void OnJoinClick()
    {
        if(!lobbyID.IsValid())
        {
            GameManager.expPanel1.Warn("该房间不存在".Trans());
            ClearLobby();
            return;
        }
        int uNum = SteamMatchmaking.GetNumLobbyMembers(lobbyID);
        int uLim = SteamMatchmaking.GetLobbyMemberLimit(lobbyID);
        if (uNum >= uLim)//判断房间人数是否已满
        {
            GameManager.expPanel1.Warn("人数已满".Trans());
            return;
        }
        SteamMatchmaking.JoinLobby(lobbyID);
    }
    public void SetLobby(CSteamID id,string name,int uNum,int uLim)
    {
        lobbyID = id;
        lobName = name;
        lobNameTxt.text = lobName.FiltName(GameConfig.bloRmNa);
        userNumTxt.text = string.Format("{0}/{1}",uNum,uLim);
        joinBtn.gameObject.SetActive(true);
    }
    public void ClearLobby()
    {
        lobbyID = CSteamID.Nil;
        lobName = "";
        lobNameTxt.text = "";
        userNumTxt.text = "";
        joinBtn.gameObject.SetActive(false);
    }
}
