using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using UnityEngine.UI;
using System;
using Random = UnityEngine.Random;
using UnityEngine.SceneManagement;

public class MatchPan : MonoBehaviour
{
    public static MatchPan instance;
    public List<ModeText> modeTexts;//包含排位（暂不可用）、休闲、关闭
    public List<FiltText> filtTexts;
    public static List<ulong> lobIDs;//符合条件的备选房间
    public static GameObject configPan;
    public static GameObject maskPan;
    public static Button lastModeBtn;
    public static Button nextModeBtn;
    public static Button lastFiltBtn;//控制距离筛选条件distanceFilter
    public static Button nextFiltBtn;
    public static Button toSelect;
    public static Button confirm;
    public static Button cancel;
    public static Text modeTxt;
    public static Text filtTxt;
    public static int modeInd = 0;
    public static int filtInd = 0;
    public static ulong ownLobID;//自己创建的房间的ID
    public static List<Item> radList;//判断host是否已经随机好了对战所需的数据，避免重复随机
    public static ELobbyDistanceFilter distanceFilter;
    public const int maxMember = 2; 
    public const int maxLob = 30;
    private static Coroutine matchCoroutine;

    private void Awake()
    {
        instance = this;
        //获取引用、绑定
        configPan = transform.Find("ConfigPan").gameObject;
        maskPan = transform.Find("MaskPan").gameObject;
        lastModeBtn = configPan.transform.Find("ModeSel/Last").GetComponent<Button>();
        nextModeBtn = configPan.transform.Find("ModeSel/Next").GetComponent<Button>();
        lastFiltBtn = configPan.transform.Find("FilterSel/Last").GetComponent<Button>();
        nextFiltBtn = configPan.transform.Find("FilterSel/Next").GetComponent<Button>();
        toSelect = configPan.transform.Find("ToSelect").GetComponent<Button>();
        confirm = configPan.transform.Find("Confirm").GetComponent<Button>();
        cancel=maskPan.transform.Find("Cancel").GetComponent<Button>();
        modeTxt= configPan.transform.Find("ModeSel/Text").GetComponent<Text>();
        filtTxt = configPan.transform.Find("FilterSel/Text").GetComponent<Text>();
        lastModeBtn.onClick.AddListener(OnLastMode);
        nextModeBtn.onClick.AddListener(OnNextMode);
        lastFiltBtn.onClick.AddListener(OnLastFilt);
        nextFiltBtn.onClick.AddListener(OnNextFilt);
        toSelect.onClick.AddListener(OnToSelect);
        confirm.onClick.AddListener(OnConfirm);
        cancel.onClick.AddListener(OnCancel);
    }
    private void OnEnable()
    {
        modeTxt.text = instance.modeTexts[modeInd].text.Trans();
        filtTxt.text = instance.filtTexts[filtInd].text.Trans();
        maskPan.SetActive(false);
        configPan.SetActive(true);
    }
    private void OnDisable()
    {
        
    }
    private static void OnCancel()//取消匹配
    {
        maskPan.SetActive(false);
        configPan.SetActive(true);
        MenuManager.instance.leftPan.SetActive(true);
        My.duelMode = DuelMode.Null;
        StopMatching();
        SteamMatchmaking.LeaveLobby((CSteamID)ownLobID);//离开自己创建的房间
        ownLobID = 0;
        P2PManager.curLobID = 0;
    }
    private static void OnToSelect()
    {
        SceneManager.LoadScene("select");
    }
    private static void OnConfirm()
    {
        if (instance.modeTexts[modeInd].mode == DuelMode.Null)
        {
            instance.gameObject.SetActive(false);
            return;
        }
        if (!SteamManager.Initialized)//判断steam是否启动
        {
            GameManager.expPanel1.Warn("未检测到steam".Trans());
            instance.gameObject.SetActive(false);
            return;
        }
        if (My.selGroup == Group.NoGroup || My.selAsName == null || My.selHS == HomeSkill.Null)
        {
            GameManager.expPanel1.Warn("设定阵容提示B".Trans());
            return;
        }
        if(!SteamLobPan.registered)
        {
            SteamLobPan.RegistCb();
        }
        DuelConfig.exHomeHP = WConfig.exHPDef;
        DuelConfig.startEnergy = WConfig.enerDef;
        DuelConfig.startCash = WConfig.cashDef;
        DuelConfig.turnTime = WConfig.timeDef;
        My.duelMode = instance.modeTexts[modeInd].mode;
        distanceFilter = instance.filtTexts[filtInd].filt;
        radList = null;
        StartMatching();
    }
    public static void StartMatching()
    {
        if (instance == null)
            return;
        maskPan.SetActive(true);
        configPan.SetActive(false);
        MenuManager.instance.leftPan.SetActive(false);
        cancel.interactable = true;
        if (matchCoroutine != null)
        { instance.StopCoroutine(matchCoroutine); }
        matchCoroutine = instance.StartCoroutine(Matching());
    }
    public static void StopMatching()
    {
        if (instance == null)
            return;
        if (matchCoroutine != null)
        { instance.StopCoroutine(matchCoroutine); }
        cancel.interactable = false;
    }
    public static IEnumerator Matching()
    {
        float interval=1;
        while (true)
        {
            lobIDs = new List<ulong>();
            //建自己的房
            if (P2PManager.curLobID == 0)//当前不在任何房间中
            { SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, maxMember); }
            //遍历其他人的房，把满足条件(版本、模式、空位)的房间加入到自己List中
            string modeStr = My.duelMode.ToString();
            SteamMatchmaking.AddRequestLobbyListResultCountFilter(maxLob);
            SteamMatchmaking.AddRequestLobbyListStringFilter("mode", modeStr, ELobbyComparison.k_ELobbyComparisonEqual);
            SteamMatchmaking.AddRequestLobbyListStringFilter("ver", GameManager.version.ToString(), ELobbyComparison.k_ELobbyComparisonEqual);
            SteamMatchmaking.AddRequestLobbyListStringFilter("oppID", 0.ToString(), ELobbyComparison.k_ELobbyComparisonEqual);//不处于等待重连
            SteamMatchmaking.AddRequestLobbyListFilterSlotsAvailable(1);//有空位
            SteamMatchmaking.AddRequestLobbyListDistanceFilter(distanceFilter);
            SteamMatchmaking.RequestLobbyList();
            yield return new WaitForSeconds(interval);
            //NetManager.AddPrintT("OnMatching");
            if (lobIDs.Count>0)//如果有符合条件的房间，随机选一个加入
            {
                NetManager.AddPrint("Matching found lob");
                int lobInd=Random.Range(0, lobIDs.Count);
                CSteamID csRadID = (CSteamID)lobIDs[lobInd];
                CSteamID curCSID = (CSteamID)P2PManager.curLobID;
                if (csRadID.IsValid())
                {
                    SteamMatchmaking.SetLobbyJoinable(curCSID, false);
                    SteamMatchmaking.JoinLobby(csRadID);
                    cancel.interactable = false;
                    yield break;//停止协程防止同时加入多个战斗
                }
            }
        }
    }
    private static void OnLastMode()
    {
        if(modeInd==0)
        { modeInd = instance.modeTexts.Count - 1; }
        else
        { modeInd--; }
        modeTxt.text = instance.modeTexts[modeInd].text.Trans();
    }
    private static void OnNextMode()
    {
        if (modeInd == instance.modeTexts.Count - 1)
        { modeInd = 0; }
        else
        { modeInd++; }
        modeTxt.text = instance.modeTexts[modeInd].text.Trans();
    }
    private static void OnLastFilt()
    {
        if (filtInd == 0)
        { filtInd = instance.filtTexts.Count - 1; }
        else
        { filtInd--; }
        filtTxt.text = instance.filtTexts[filtInd].text.Trans();
    }
    private static void OnNextFilt()
    {
        if (filtInd == instance.filtTexts.Count - 1)
        { filtInd = 0; }
        else
        { filtInd++; }
        filtTxt.text = instance.filtTexts[filtInd].text.Trans();
    }
}
[Serializable]
public struct ModeText
{
    public DuelMode mode;
    public string text;
}
[Serializable]
public struct FiltText
{
    public ELobbyDistanceFilter filt;
    public string text;
}
