using System;
using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using System.Data;
using System.IO;
using Excel;

public static class Tool
{
    public static List<T1> DuplicateList<T1>(List<T1> list)//复制List
    {
        List<T1> newList = new List<T1>();
        newList.AddRange(list);
        return newList;
    }
    public static void SetAutoSizeText(Text text, string str)//根据文本量自动设置Text高度
    {
        text.text = str;
        RectTransform rf = text.GetComponent<RectTransform>();

        float preferredHeight = text.preferredHeight; //通过text.preferredHeight获取理想text高度值
        if(preferredHeight>500)//不能超过最大高度
        { preferredHeight = 500; }
        rf.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
    }
    public static void SetAutoSizeText(TMP_Text tmp)//这个方法的作用被ContentSizeFitter替代了
    {
        RectTransform rf = tmp.GetComponent<RectTransform>();

        float preferredHeight = tmp.preferredHeight; //通过text.preferredHeight获取理想text高度值
        if (preferredHeight > 500)//不能超过最大高度
        { preferredHeight = 500; }
        rf.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tmp.preferredHeight);
    }
    public static float GetAnimatorTime(Animator animator, string animatName=null)//animatName是状态机里对应模块的名字
    {
        float time = 0;//动画模块持续时间
        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
        if (animatName == null)//如果没给模块名就直接返回第一个模块的时间
        {
            return clips[0].length;
        }
        foreach (AnimationClip clip in clips)
        {
            if (animatName!=null&&clip.name.Equals(animatName))
            {
                time = clip.length;
                break;
            }
        }
        return time;
    }
    public static SpriteRenderer CreatSprite(Sprite spr)
    {
        GameObject gameObject = new GameObject();
        SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = spr;
        return spriteRenderer;
    }
    public static void ChangeSprSize(SpriteRenderer sprRen,float sizeX,float sizeY)
    {
        float xSca = sizeX / (sprRen.bounds.size.x / sprRen.transform.localScale.x);
        float ySca = sizeY / (sprRen.bounds.size.y / sprRen.transform.localScale.y);
        sprRen.transform.localScale = new Vector2(xSca, ySca);
    }
    public static float Sign(float num)//判断根据正负返回-1、1、0
    {
        if (num < 0)
        { return -1; }
        else if (num > 0)
        { return 1; }
        else
        { return 0; }
    }
    public static float Sign2(float num)//对绝对值大于1的数，根据正负返回-1、1、0
    {
        if (num <= -1)
        { return -1; }
        else if (num >= 1)
        { return 1; }
        else
        { return 0; }
    }
    public static void CopyText(string text)
    {
        TextEditor editor = new TextEditor();
        editor.text = text;
        editor.SelectAll();
        editor.Copy();
    }
    public static string FiltName(this string name,bool block)//和谐名字
    {
        if (block)
        { return "****"; }
        else
        { return name; }
    }
    public static string Trans(this string key)//多语言翻译
    {
        if (LangManager.langDic[LangManager.Lang].ContainsKey(key))
        {
            return LangManager.langDic[LangManager.Lang][key];
        }
        else
        {
            return key;
        }
    }
    public static string FindKey(Dictionary<string, string> dict,string value)//根据value返回（第一个）对应的key
    {
        string key = dict.FirstOrDefault(x => x.Value == value).Key;
        return key;
    }
    public static void AddPointEnter(this GameObject obj, UnityAction<BaseEventData> call)
    {
        EventTrigger eventTrigger = obj.GetComponent<EventTrigger>();
        if (eventTrigger == null)
        {
            eventTrigger = obj.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerEnter;

        entry.callback.AddListener(call);

        eventTrigger.triggers.Add(entry);
    }
    public static void AddPointExit(this GameObject obj, UnityAction<BaseEventData> call)
    {
        EventTrigger eventTrigger = obj.GetComponent<EventTrigger>();
        if (eventTrigger == null)
        {
            eventTrigger = obj.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerExit; 

        entry.callback.AddListener(call);

        eventTrigger.triggers.Add(entry);
    }
    public static void SetTmpText(this TMP_Text tmp, string str)
    {
        tmp.text = EntryTMP.ProcessText(str);
    }
    public static DataRowCollection ReadExcel(string filePath, int sheetNum, ref int columnNum, ref int rowNum)
    {
        FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);//适用于后缀为xlsx的表格。如果是xls文件则用ExcelReaderFactory.CreateBinaryReader
        DataSet dataSet = excelReader.AsDataSet();
        excelReader.Close();
        columnNum = dataSet.Tables[sheetNum].Columns.Count;//返回列数
        rowNum = dataSet.Tables[sheetNum].Rows.Count;//返回行数
        return dataSet.Tables[sheetNum].Rows;//返回各行包含的数据
    }
    public static KeyCode GetPressedKeyCode()
    {
        foreach (KeyCode code in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(code))
            {
                return code;
            }
        }
        return KeyCode.None;
    }
}
