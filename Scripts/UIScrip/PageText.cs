using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PageText : MonoBehaviour
{
    public PageTextM ptManager;
    public Text text;//显示区域
    public TextAsset teA;//需要加载的文本文件
    protected string content;//完整的文本内容
    protected string remainCon;//当前页以后的剩余内容
    protected List<string> strs;//每页里的文本
    public Button lastBtn;//上页
    public Button nextBtn;//下页
    public Button closeBtn;//关闭
    protected int page;
    protected List<string> Strs
    {
        get
        {
            if(strs==null)//防止出BUG
            { strs = new List<string>(); }
            return strs;
        }
        set { strs = value; }
    }
    public virtual string Content
    {
        get
        {
            if (content == null)//防止出BUG
            { content = LoadContent(); }
            return content;
        }
        set { content = value; }
    }

    private void Start()
    {
        if (ptManager == null)//防止PT和PTM发生冲突
        {
            lastBtn.onClick.AddListener(OnLastBtn);
            nextBtn.onClick.AddListener(OnNextBtn);
            closeBtn.onClick.AddListener(OnClose);
        }
    }
    private void OnEnable()
    {
        if (ptManager != null || text == null)
            return;
        OpenBook();
    }
    public void OnLastBtn()
    {
        page--;
        nextBtn.interactable = true;
        text.text = strs[page - 1];
        if (page <= 1)
        { lastBtn.interactable = false; }
    }
    public void OnNextBtn()
    {
        page++;
        lastBtn.interactable = true;
        if (strs.Count < page)
        {
            remainCon = remainCon.Trim();//去掉头尾的空白
            SetText(text, remainCon);
            strs.Add(text.text);
            remainCon = remainCon.Substring(text.text.Length);
        }
        else
        {
            text.text = strs[page - 1];
        }
        if (strs.Count < page + 1 && remainCon.Length <= 0)//如果这是最后一页则禁用nextBtn
        { nextBtn.interactable = false; }
    }
    public void OnClose()
    {
        gameObject.SetActive(false);
    }
    public virtual string LoadContent()//可根据需要在子类重写
    {
        return teA.text.Trim();
    }
    public static void SetText(Text textCom, string str)//截断掉超出显示区域的文本
    {
        str = str.Replace(" ", "\u00A0");//解决空格问题
        var generator = new TextGenerator();
        var rectTransform = textCom.GetComponent<RectTransform>();
        var settings = textCom.GetGenerationSettings(rectTransform.rect.size);
        generator.Populate(str, settings);
        var characterCountVisible = generator.characterCountVisible;
        var updatedText = str;
        if (str.Length > characterCountVisible)
        {
            updatedText = str.Substring(0, characterCountVisible);
        }
        textCom.text = updatedText;
    }
    public virtual void OpenBook()//显示第1页
    {
        page = 1;
        if (Strs.Count < page)//如果之前没有第1页
        {
            SetText(text, Content);
            Strs.Add(text.text);
            remainCon = Content.Substring(text.text.Length);
        }
        else//如果之前已经有第1页
        {
            text.text = Strs[0];
        }
        lastBtn.interactable = false;
        nextBtn.interactable = true;
        if (Strs.Count < page + 1 && remainCon.Length <= 0)//如果这是最后一页则禁用nextBtn
        { nextBtn.interactable = false; }
    }
}
