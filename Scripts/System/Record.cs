using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Linq;

public class Record//玩家对战记录
{
    public int score;//分数
    public int winTime;//胜场
    public int loseTime;//负场
    public int winStreak;//连胜
    public int winStreakM;//最大连胜

    public Record()
    {
        score = My.Score;
        winTime = My.winTime;
        loseTime = My.loseTime;
        winStreakM = My.winStreakM;
        winStreak = My.WinStreak;
    }
    public static void SaveRec()//保存
    {
        Record record = new Record();
        string jsonS = JsonUtility.ToJson(record);
        try//防止同一台电脑开多个端口导致冲突
        {
            using (StreamWriter sw = new StreamWriter(Application.persistentDataPath + "/Record.rcd"))
            {
                sw.Write(jsonS);
                sw.Close();
            }
        }
        catch (IOException ex)
        {
            NetManager.AddPrint(ex.Message);
        }
    }
    public static void LoadRec()//读取
    {
        Record record = null;
        if (File.Exists(Application.persistentDataPath + "/Record.rcd"))//已经有存档的情况
        {
            StreamReader sr = new StreamReader(Application.persistentDataPath + "/Record.rcd");
            string jsonStr = sr.ReadToEnd();//从数据流的当前位置（起点）读取至末尾
            record = JsonUtility.FromJson<Record>(jsonStr);//将json还原为具体的对象
            sr.Close();
        }
        if (record != null)
        {
            My.Score = record.score;
            My.winTime = record.winTime;
            My.loseTime = record.loseTime;
            My.winStreakM = record.winStreakM;
            My.WinStreak = record.winStreak;
        }
        else//之前没有存档的情况
        {
            My.Score = 300;
            My.winTime = 0;
            My.loseTime = 0;
            My.winStreakM = 0;
            My.WinStreak = 0;
        }
    }
    public static void SaveMemo()
    {
        SaveMonColl();
        SaveCombNote(); 
        if (My.ident == Identity.Duelist)
        {
            if (DuelManager.gameResult != -2)
            {
                DuelHistory dh = new DuelHistory();
                dh.Set(DuelManager.gameResult);
                GameManager.dhList.Add(dh);
                if(GameManager.dhList.Count>20)
                { GameManager.dhList.RemoveAt(0); }
                SaveDuelHistories();
            }
        }
    }
    public static void LoadMemo()
    {
        LoadMonColl();
        LoadCombNote();
        LoadDuelHistories();
    }
    public static void SaveMonColl()
    {
        string jsonStr = JsonConvert.SerializeObject(GameManager.monCollDic);
        try
        {
            using (StreamWriter sw = new StreamWriter(Application.persistentDataPath + "/Collect.rcd"))
            {
                sw.Write(jsonStr);
                sw.Close();
            }
        }
        catch (IOException ex)
        {
            NetManager.AddPrint(ex.Message);
        }
    }
    public static void LoadMonColl()
    {
        if (File.Exists(Application.persistentDataPath + "/Collect.rcd"))//已经有存档的情况
        {
            StreamReader sr = new StreamReader(Application.persistentDataPath + "/Collect.rcd");
            string jsonStr = sr.ReadToEnd();//从数据流的当前位置（起点）读取至末尾
            GameManager.monCollDic = JsonConvert.DeserializeObject<Dictionary<string, bool>>(jsonStr);
            List<string> exKeyMC = GameManager.monCollDic.Keys.Except(GameManager.monDataDic.Keys).ToList();//检查monCollDic的Key是否比monDataDic多
            List<string> exKeyMD = GameManager.monDataDic.Keys.Except(GameManager.monCollDic.Keys).ToList();//检查monCollDic的Key是否比monDataDic少
            foreach (var s in exKeyMC)
            {
                GameManager.monCollDic.Remove(s);
            }
            foreach (var s in exKeyMD)
            {
                GameManager.monCollDic.Add(s,false);
            }
            sr.Close();
        }
        else//之前没有存档的情况
        {
            GameManager.monCollDic = new Dictionary<string, bool>();
            foreach (var kv in GameManager.monDataDic)
            {
                GameManager.monCollDic.Add(kv.Key, false);
            }
        }
    }
    public static void SaveCombNote()
    {
        string jsonStr = JsonConvert.SerializeObject(GameManager.combNoteDic);
        try
        {
            using (StreamWriter sw = new StreamWriter(Application.persistentDataPath + "/CombNote.rcd"))
            {
                sw.Write(jsonStr);
                sw.Close();
            }
        }
        catch (IOException ex)
        {
            NetManager.AddPrint(ex.Message);
        }
    }
    public static void LoadCombNote()
    {
        if (File.Exists(Application.persistentDataPath + "/CombNote.rcd"))//已经有存档的情况
        {
            StreamReader sr = new StreamReader(Application.persistentDataPath + "/CombNote.rcd");
            string jsonStr = sr.ReadToEnd();//从数据流的当前位置（起点）读取至末尾
            GameManager.combNoteDic = JsonConvert.DeserializeObject<Dictionary<Item, bool>>(jsonStr);
            List<Item> ciList = new List<Item>();//实际的合成道具的List
            foreach (var kv in GameManager.itemDic)
            {
                if (kv.Value.type != ItemType.Comb)
                { continue; }
                ciList.Add(kv.Key);
            }
            List<Item> exKeyCN = GameManager.combNoteDic.Keys.Except(ciList).ToList();//检查combNoteDic的Key是否比ciList多
            List<Item> exKeyCI = ciList.Except(GameManager.combNoteDic.Keys).ToList();//检查combNoteDic的Key是否比ciList少
            foreach (var it in exKeyCN)//移除多余的
            {
                GameManager.combNoteDic.Remove(it);
            }
            foreach (var it in exKeyCI)//补充缺少的
            {
                GameManager.combNoteDic.Add(it,false);
            }
            sr.Close();
        }
        else//之前没有存档的情况
        {
            GameManager.combNoteDic = new Dictionary<Item, bool>();
            foreach (var kv in GameManager.itemDic)
            {
                if (kv.Value.type != ItemType.Comb)
                { continue; }
                GameManager.combNoteDic.Add(kv.Key, false);
            }
        }
    }
    public static void SaveDuelHistories()
    {
        string jsonStr = JsonConvert.SerializeObject(GameManager.dhList);
        try//防止同一台电脑开多个端口导致冲突
        {
            using (StreamWriter sw = new StreamWriter(Application.persistentDataPath + "/DHs.rcd"))
            {
                sw.Write(jsonStr);
                sw.Close();
            }
        }
        catch (IOException ex)
        {
            NetManager.AddPrint(ex.Message);
        }
    }
    public static void LoadDuelHistories()
    {
        if (File.Exists(Application.persistentDataPath + "/DHs.rcd"))//已经有存档的情况
        {
            StreamReader sr = new StreamReader(Application.persistentDataPath + "/DHs.rcd");
            string jsonStr = sr.ReadToEnd();//从数据流的当前位置（起点）读取至末尾
            GameManager.dhList = JsonConvert.DeserializeObject<List<DuelHistory>>(jsonStr);
            sr.Close();
        }
        else//之前没有存档的情况
        {
            GameManager.dhList = new List<DuelHistory>();
        }
    }
}
