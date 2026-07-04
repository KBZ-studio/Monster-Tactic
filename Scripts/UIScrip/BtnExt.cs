using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 按钮通用音效脚本，以后可能会扩展特效
/// </summary>
public class BtnExt : MonoBehaviour,IPointerClickHandler
{
    public BtnType type;
    private Button btn;

    private void Awake()
    {
        btn = GetComponentInChildren<Button>();
        if (btn == null)
            return;
        AddListener();
    }

    public void AddListener()
    {
        btn.onClick.AddListener(ClickSV);
        btn.onClick.AddListener(ClickEff);
    }
    private void ClickSV()
    {
        SoundManager.PlaySV(GameManager.btnSvDic[type]);
    }
    private void ClickEff()
    {
        //根据当前type来产生不同的点击特效
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (btn != null)
            return;
        ClickSV();
        ClickEff();
    }
}
public enum BtnType
{
    TypeA,//小按钮
    TypeB,//中大按钮
    TypeC,//转换按钮
    TypeD,//翻页按钮
    TypeE,//图片按钮
    TypeF,
}
[Serializable]
public struct BtnTypeSV
{
    public BtnType type;
    public AudioClip clip;
}

