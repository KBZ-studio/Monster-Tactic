using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LangManager : MonoBehaviour
{
    private static Language lang;
    public static Language Lang
    {
        get { return lang; }
        set
        {
            Language oldLang = lang;
            lang = value;
            PlayerPrefs.SetString("lang", lang.ToString());
            if(oldLang!=lang)
            {
                GameManager.expPanel1.Warn("重启提示A".Trans());
            }
        }
    }
    public static Dictionary<Language, Dictionary<string, string>> langDic;//语言字典
    public static Dictionary<string, string> chnDic;//中文字典
    public static Dictionary<string, string> engDic;//英语字典
    public static Dictionary<string, string> jpDic;//日语字典
    public static Dictionary<string, string> tChDic;//繁体中文字典
    public static Dictionary<string, string> rusDic;//俄语字典
    public static Dictionary<string, string> spnDic;//西班牙语字典

    private void Awake()
    {
        lang= (Language)Enum.Parse(typeof(Language),PlayerPrefs.GetString("lang", "Chinese")); 
        langDic = new Dictionary<Language, Dictionary<string, string>>();
        chnDic = new Dictionary<string, string>();
        engDic = new Dictionary<string, string>();
        jpDic = new Dictionary<string, string>();
        tChDic = new Dictionary<string, string>();
        rusDic = new Dictionary<string, string>();
        spnDic = new Dictionary<string, string>();
        langDic.Add(Language.Chinese, chnDic);
        langDic.Add(Language.English, engDic);
        langDic.Add(Language.Japanese, jpDic);
        langDic.Add(Language.TChinese, tChDic);
        langDic.Add(Language.Russian, rusDic);
        langDic.Add(Language.Spanish, spnDic);
        //将json里的内容装入字典里
        TextAsset transTA = Resources.Load<TextAsset>("Text/Trans");
        string transText = transTA.text;
        JsonData trJd = JsonMapper.ToObject(transText);
        foreach (JsonData jd in trJd)
        {
            string key = jd["key"].ToString();
            string ch = jd["Chinese"].ToString();
            string eng= jd["English"].ToString();
            string jap = jd["Japanese"].ToString();
            string tCh = jd["T.Chinese"].ToString();
            string rus = jd["Russian"].ToString();
            string spn = jd["Spanish"].ToString();
            if (!chnDic.ContainsKey(key))
            { chnDic.Add(key, ch); }
            if (!engDic.ContainsKey(key))
            { engDic.Add(key, eng); }
            if (!jpDic.ContainsKey(key))
            { jpDic.Add(key, jap); }
            if (!tChDic.ContainsKey(key))
            { tChDic.Add(key, tCh); }
            if (!rusDic.ContainsKey(key))
            { rusDic.Add(key, rus); }
            if (!spnDic.ContainsKey(key))
            { spnDic.Add(key, spn); }
        }
        Resources.UnloadAsset(transTA);//释放内存
    }
    public static string Trans(string key)
    {
        if(langDic[lang].ContainsKey(key))
        {
            return langDic[lang][key];
        }
        else
        {
            return key;
        }
    }
    public static void SetUI()//进入场景时同步语言的方法
    {
        Text[] texts = Resources.FindObjectsOfTypeAll<Text>();//包含预制体里的txt
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].text = Trans(texts[i].text);
        }
    }
}
public enum Language
{
    Chinese,
    TChinese,
    English,
    Japanese,
    Russian,
    Spanish
}
