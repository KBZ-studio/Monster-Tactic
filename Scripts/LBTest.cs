using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;

public class LBTest : MonoBehaviour
{
    // 定义排行榜名称，需与你在Steam后台创建的一致
    private const string LEADERBOARD_NAME = "YourLeaderboardName";
    private SteamLeaderboard_t currentLeaderboard;

    // 创建CallResult来处理异步回调
    private CallResult<LeaderboardFindResult_t> callResultFind;
    private CallResult<LeaderboardScoreUploaded_t> callResultUpload;
    // 新增CallResult用于处理下载回调
    private CallResult<LeaderboardScoresDownloaded_t> callResultDownload;

    // 在游戏开始时初始化，获取排行榜句柄
    void Start()
    {
        callResultFind = CallResult<LeaderboardFindResult_t>.Create(OnFindLeaderboard);
        callResultUpload = CallResult<LeaderboardScoreUploaded_t>.Create(OnScoreUploaded);
        // ... (原有的初始化代码)
        callResultDownload = CallResult<LeaderboardScoresDownloaded_t>.Create(OnScoresDownloaded);
        FindLeaderboard();
    }

    void FindLeaderboard()
    {
        SteamAPICall_t handle = SteamUserStats.FindLeaderboard(LEADERBOARD_NAME);
        callResultFind.Set(handle);
    }

    // 获取排行榜句柄的回调
    private void OnFindLeaderboard(LeaderboardFindResult_t pCallback, bool bIOFailure)
    {
        if (!bIOFailure && pCallback.m_bLeaderboardFound != 0)
        {
            currentLeaderboard = pCallback.m_hSteamLeaderboard;
            Debug.Log("找到排行榜！");
        }
        else
        {
            Debug.LogError("未找到排行榜！");
        }
    }

    // 上传分数的公共方法，需传入分数
    public void UploadScore(int score)
    {
        if (currentLeaderboard.m_SteamLeaderboard == 0)
        {
            Debug.LogError("排行榜未初始化！");
            return;
        }

        // 此处我们使用 "KeepBest" 方法，即仅当新分数更高时才更新
        SteamAPICall_t handle = SteamUserStats.UploadLeaderboardScore(currentLeaderboard,
                                        ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest,
                                        score, null, 0);
        callResultUpload.Set(handle);
    }

    // 分数上传完成后的回调
    private void OnScoreUploaded(LeaderboardScoreUploaded_t pCallback, bool bIOFailure)
    {
        if (!bIOFailure && pCallback.m_bSuccess != 0)
        {
            Debug.Log($"分数 {pCallback.m_nScore} 上传成功！全球排名: {pCallback.m_nGlobalRankNew}");
        }
        else
        {
            Debug.LogError("分数上传失败！");
        }
    }
    // 获取前100名排行榜
    public void DownloadTop100Scores()
    {
        if (currentLeaderboard.m_SteamLeaderboard == 0)
        {
            Debug.LogError("排行榜未初始化！");
            return;
        }

        // 从开头（排名第1）获取100个条目
        SteamAPICall_t handle = SteamUserStats.DownloadLeaderboardEntries(currentLeaderboard,
                                            ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal,
                                            1, 100);
        callResultDownload.Set(handle);
    }

    // 获取当前用户周围的排名
    public void DownloadScoresAroundUser(int entriesAround = 5)
    {
        if (currentLeaderboard.m_SteamLeaderboard == 0)
        {
            Debug.LogError("排行榜未初始化！");
            return;
        }

        // 下载当前用户之前和之后各5条（共11条）的数据
        SteamAPICall_t handle = SteamUserStats.DownloadLeaderboardEntries(currentLeaderboard,
                                            ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser,
                                            -entriesAround, entriesAround);
        callResultDownload.Set(handle);
    }

    // 处理下载数据的回调
    private void OnScoresDownloaded(LeaderboardScoresDownloaded_t pCallback, bool bIOFailure)
    {
        if (bIOFailure)
        {
            Debug.LogError("下载排行榜数据失败！");
            return;
        }

        // 清除旧的UI条目
        ClearLeaderboardUI();

        // 遍历获取到的所有条目
        for (int i = 0; i < pCallback.m_cEntryCount; i++)
        {
            LeaderboardEntry_t entry;
            // 注意：不需要额外数据时，参数应设为 null 和 0，以避免内存问题[reference:2]
            if (SteamUserStats.GetDownloadedLeaderboardEntry(pCallback.m_hSteamLeaderboardEntries, i, out entry, null, 0))
            {
                // 通过SteamID获取玩家昵称
                string playerName = SteamFriends.GetFriendPersonaName(entry.m_steamIDUser);

                // 在此更新你的UI，例如：
                // UpdateLeaderboardUI(entry.m_nGlobalRank, playerName, entry.m_nScore);
                Debug.Log($"排名:{entry.m_nGlobalRank} | 玩家:{playerName} | 分数:{entry.m_nScore}");
            }
        }
    }

    // 清除排行榜UI内容的辅助方法
    private void ClearLeaderboardUI()
    {
        // 根据你的UI实现来编写清理逻辑，例如：
        // foreach (Transform child in leaderboardContentTransform) Destroy(child.gameObject);
    }

    // 更新单条排行榜UI的辅助方法
    private void UpdateLeaderboardUI(int rank, string name, int score)
    {
        // 实例化预制件，填充Rank、Name、Score文本，并添加到Content
        // 如果你的UI组件预设了“自身”高亮的逻辑，可以在此判断当前用户是否为自己
        // if (entry.m_steamIDUser == SteamUser.GetSteamID()) { /* 高亮显示 */ }
    }
}
