using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 使用标签管理多个子物体的PageText
/// </summary>
public class PageTextM : MonoBehaviour
{
    public List<BtnPT> btnPTs;
    private Dictionary<Button, BtnPT> btnPtDic;
    private Button selTag;
    public Button lastBtn;//上页
    public Button nextBtn;//下页
    public Button closeBtn;//关闭
    public Text text;//显示区域

    private void Awake()
    {
        btnPtDic = new Dictionary<Button, BtnPT>();
        foreach (var btnPT1 in btnPTs)
        {
            btnPtDic.Add(btnPT1.btn, btnPT1);
            btnPT1.btn.onClick.AddListener(() => { ChangeBook(btnPT1); });
            btnPT1.pageText.ptManager = this;
            btnPT1.pageText.text = text;
            btnPT1.pageText.lastBtn = lastBtn;
            btnPT1.pageText.nextBtn = nextBtn;
            btnPT1.pageText.closeBtn = closeBtn;
        }
        lastBtn.onClick.AddListener(OnLastBtn);
        nextBtn.onClick.AddListener(OnNextBtn);
        closeBtn.onClick.AddListener(OnClose);
    }
    private void OnEnable()
    {
        if (btnPTs == null)
            return;
        if(selTag==null)//根据第1个标签打开对应PT的内容
        {
            ChangeBook(btnPTs[0]);
        }
        else//则根据selTag来显示对应的内容
        {
            ChangeBook(btnPtDic[selTag]); 
        }
    }
    private void OnLastBtn()
    {
        btnPtDic[selTag].pageText.OnLastBtn();
    }
    private void OnNextBtn()
    {
        btnPtDic[selTag].pageText.OnNextBtn();
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
    private void ChangeBook(BtnPT btnPT)
    {
        btnPT.pageText.OpenBook();
        SetTags(btnPT);
    }
    private void SetTags(BtnPT btnPT)
    {
        selTag = btnPT.btn;
        foreach (var btnPT1 in btnPTs)
        {
            if (btnPT1.btn == selTag)//突显选中Tag
            {
                btnPT1.btn.transform.localScale = new Vector2(1.2f, 1.2f);
            }
            else//还原其他Tag
            {
                btnPT1.btn.transform.localScale = new Vector2(1f, 1f);
            }
        }
    }
}
[Serializable]
public struct BtnPT
{
    public Button btn;
    public PageText pageText;
}
