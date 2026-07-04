using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;
using System;
using UnityEngine.UI;


public class LbPan : MonoBehaviour
{
    public GameObject barPref;
    public List<LbTypeSpr> typeSprs;
    public List<DsModeSpr> modeSprs;
    public static LbPan instance;
    private static Transform barParent;
    public static Button typeBtn;
    public static Button modeBtn;
    public static Image typeImg;//排行榜类型按钮图片，会变
    public static Image modeImg;//筛选模式按钮图片，会变
    public static Text promTxt;//提示文字
    private const string lbCasName = "休闲分";
    private static SteamLeaderboard_t curLb;//当前正在加载的Lb
    private static SteamLeaderboard_t casLb;//休闲分的Lb
    private static bool upSucc;//是否成功上传自己的数据
    public static bool isLoading;//是否处于正在获取数据的过程中
    private static Coroutine showCoroutine;//加载显示排行榜时的协程
    private static LbType lbType;
    private static DsMode dsMode;
    public static int typeInd = 0;
    public static int modeInd = 0;

    private static CallResult<LeaderboardFindResult_t> callResultFind;
    private static CallResult<LeaderboardScoreUploaded_t> callResultUpload;
    private static CallResult<LeaderboardScoresDownloaded_t> callResultDownload;
    public static bool registered = false;//是否绑定过回调函数

    private void Awake()
    {
        instance = this;
        barParent = transform.Find("List/Bars");
        promTxt= transform.Find("Prompt/Text").GetComponent<Text>();
        typeBtn = transform.Find("TypeBtn").GetComponent<Button>();
        modeBtn = transform.Find("ModeBtn").GetComponent<Button>();
        typeImg = typeBtn.GetComponent<Image>();
        modeImg = modeBtn.GetComponent<Image>();
        typeBtn.onClick.AddListener(OnTypeClick);
        modeBtn.onClick.AddListener(OnModeClick);
        SetType(typeInd);
        SetMode(modeInd);
        SetCalResult();
    }
    private void OnEnable()
    {
        if (!SteamManager.Initialized)//判断steam是否启动
        {
            GameManager.expPanel1.Warn("未检测到steam".Trans());
            return;
        }
        upSucc = false;
        showCoroutine = StartCoroutine(ShowLb());
    }
    private void OnDisable()
    {
        if (isLoading && showCoroutine != null)
        {
            instance.StopCoroutine(showCoroutine);
        }
    }
    public IEnumerator ShowLb()
    {
        promTxt.gameObject.SetActive(true);
        promTxt.text = "排行榜下载中".Trans();
        isLoading = true;
        float interval = 0.5f;
        curLb = new SteamLeaderboard_t();
        string lbName = "";
        int result=0;
        if (lbType==LbType.Casual)
        { 
            curLb = casLb;
            lbName = lbCasName;
            result = My.Score;
        }
        else
        {

        }
        while (curLb.m_SteamLeaderboard == 0)
        {
            FindLeaderboard(lbName);
            yield return new WaitForSeconds(interval);
        }
        while (upSucc == false)
        {
            UploadScore(curLb, result);
            yield return new WaitForSeconds(interval);
        } 
        if (dsMode == DsMode.Global)
        { DownloadTop100Scores(curLb); }
        else if(dsMode == DsMode.Self)
        { DownloadScoresAroundUser(curLb,10); }
        else if(dsMode == DsMode.Friends)
        { DownloadFriendScores(curLb); }
    }
    public static void SetType(int index)
    {
        lbType = instance.typeSprs[index].type;
        typeImg.sprite = instance.typeSprs[index].sprite;
    }
    public static void SetMode(int index)
    {
        dsMode = instance.modeSprs[index].mode;
        modeImg.sprite = instance.modeSprs[index].sprite;
    }
    private void OnTypeClick()
    {
        if (!SteamManager.Initialized)//判断steam是否启动
        {
            GameManager.expPanel1.Warn("未检测到steam".Trans());
            return;
        }
        if (isLoading)
            return;
        if (typeSprs.Count == 1)//暂时只有休闲分的排行榜
            return;
        if(typeInd==typeSprs.Count-1)
        { typeInd = 0; }
        else
        { typeInd++; }
        SetType(typeInd);
        showCoroutine = StartCoroutine(ShowLb());
    }
    private void OnModeClick()
    {
        if (!SteamManager.Initialized)//判断steam是否启动
        {
            GameManager.expPanel1.Warn("未检测到steam".Trans());
            return;
        }
        if (isLoading)
            return;
        if (modeInd == modeSprs.Count - 1)
        { modeInd = 0; }
        else
        { modeInd++; }
        SetMode(modeInd);
        showCoroutine = StartCoroutine(ShowLb());
    }
    public void SetCalResult()
    {
        if (registered)
            return;
        callResultFind = CallResult<LeaderboardFindResult_t>.Create(OnFindLeaderboard);
        callResultUpload = CallResult<LeaderboardScoreUploaded_t>.Create(OnScoreUploaded);
        callResultDownload = CallResult<LeaderboardScoresDownloaded_t>.Create(OnScoresDownloaded);
        registered = true;
    }
    public void FindLeaderboard(string lbName)
    {
        SteamAPICall_t handle = SteamUserStats.FindLeaderboard(lbName);
        callResultFind.Set(handle);
    }
    private void OnFindLeaderboard(LeaderboardFindResult_t pCallback, bool bIOFailure)
    {
        string name = SteamUserStats.GetLeaderboardName(pCallback.m_hSteamLeaderboard);
        if (!bIOFailure && pCallback.m_bLeaderboardFound != 0)
        {
            if (name == lbCasName)
            { 
                casLb = pCallback.m_hSteamLeaderboard;
                curLb = casLb;
            }
            else//判断name是否与其他排行榜相同
            { }
            NetManager.AddPrint("找到排行榜:" + name);
        }
        else
        {
            NetManager.AddPrint("未找到排行榜");
        }
    }
    public void UploadScore(SteamLeaderboard_t lb, int score)
    {
        if (lb.m_SteamLeaderboard == 0)
        {
            NetManager.AddPrint("排行榜未初始化！");
            return;
        }
        SteamAPICall_t handle = SteamUserStats.UploadLeaderboardScore(
            lb, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodForceUpdate,
                                        score, null, 0);
        callResultUpload.Set(handle);
    }
    private void OnScoreUploaded(LeaderboardScoreUploaded_t pCallback, bool bIOFailure)// 分数上传完成后的回调
    {
        if (!bIOFailure && pCallback.m_bSuccess != 0)
        {
            NetManager.AddPrint($"分数 {pCallback.m_nScore} 上传成功！全球排名: {pCallback.m_nGlobalRankNew}");
            upSucc = true;
        }
        else
        {
            NetManager.AddPrint("分数上传失败！");
        }
    }
    public void DownloadTop100Scores(SteamLeaderboard_t lb)// 获取前100名数据
    {
        if (lb.m_SteamLeaderboard == 0)
        {
            NetManager.AddPrint("排行榜未初始化！");
            return;
        }

        // 从开头（排名第1）获取100个条目
        SteamAPICall_t handle = SteamUserStats.DownloadLeaderboardEntries(
            lb, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal,
                                            1, 100);
        callResultDownload.Set(handle);
    }
    public void DownloadFriendScores(SteamLeaderboard_t lb)// 获取steam好友的数据
    {
        if (lb.m_SteamLeaderboard == 0)
        {
            NetManager.AddPrint("排行榜未初始化！");
            return;
        }
        SteamAPICall_t handle = SteamUserStats.DownloadLeaderboardEntries(
            lb, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends,
                                            1, 100);
        callResultDownload.Set(handle);
    }
    public void DownloadScoresAroundUser(SteamLeaderboard_t lb, int entriesAround = 5)// 获取自己周围的排名
    {
        if (lb.m_SteamLeaderboard == 0)
        {
            NetManager.AddPrint("排行榜未初始化！");
            return;
        }
        // 下载当前用户之前和之后各5条（共11条）的数据
        SteamAPICall_t handle = SteamUserStats.DownloadLeaderboardEntries(
            lb, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser,
                                            -entriesAround, entriesAround);
        callResultDownload.Set(handle);
    }
    private void OnScoresDownloaded(LeaderboardScoresDownloaded_t pCallback, bool bIOFailure)//下载数据的回调
    {
        isLoading = false;//已经下载完成
        if (!barParent.gameObject.activeInHierarchy)//如果已经离开了排行榜页面
            return;
        if (bIOFailure)
        {
            promTxt.text = "排行榜下载失败".Trans();
            return;
        }
        promTxt.gameObject.SetActive(false);

        // 清除旧的UI条目
        ClearLeaderboardUI();

        // 遍历获取到的所有条目
        for (int i = 0; i < pCallback.m_cEntryCount; i++)
        {
            LeaderboardEntry_t entry;
            if (SteamUserStats.GetDownloadedLeaderboardEntry(pCallback.m_hSteamLeaderboardEntries, i, out entry, null, 0))
            {
                UpdateLbBar(entry);
            }
        }
        //假如获取到的条目没有经过排序，就加入一个barList然后用代码排序，然后依次设置parent
    }
    private void ClearLeaderboardUI()
    {
        for (int i = barParent.childCount - 1; i >= 0; i--)//先清空dhParent的所有子物体
        {
            Destroy(barParent.GetChild(i).gameObject);
        }
    }
    private void UpdateLbBar(LeaderboardEntry_t lbEnt)//创建并设置一条结果
    {
        string playerName = SteamFriends.GetFriendPersonaName(lbEnt.m_steamIDUser);
        GameObject obj = Instantiate(barPref, barParent);
        Text rankTxt = obj.transform.Find("Rank").GetComponent<Text>();
        Text nameTxt = obj.transform.Find("Name").GetComponent<Text>();
        Text resultTxt = obj.transform.Find("Result").GetComponent<Text>();
        rankTxt.text = lbEnt.m_nGlobalRank.ToString();
        nameTxt.text = playerName;
        resultTxt.text = lbEnt.m_nScore.ToString();
        if (lbEnt.m_steamIDUser.m_SteamID == SteamUser.GetSteamID().m_SteamID)
        {
            Color col = Color.green;
            rankTxt.color = col;
            nameTxt.color = col;
            resultTxt.color = col;
        }
    }
}
/// <summary>
/// 多个排行榜在这里定义，同时修改编辑器里的typeSprs
/// </summary>
public enum LbType
{
    Casual,
}
public enum DsMode
{
    Global,
    Self,
    Friends,
}
[Serializable]
public struct LbTypeSpr
{
    public LbType type;
    public Sprite sprite;
}
[Serializable]
public struct DsModeSpr
{
    public DsMode mode;
    public Sprite sprite;
}