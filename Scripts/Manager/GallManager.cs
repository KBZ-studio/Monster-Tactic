using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GallManager : MonoBehaviour
{
    public static GallManager instance;
    private int page;
    public int Page
    {
        get { return page; }
        set
        {
            page = value;
            pageText.text = string.Format("{0}/{1}", page, totalPage);
        }
    }
    private int totalPage;
    private Button lastBtn;
    private Button nextBtn;
    private Button closeBtn;
    private Text pageText;
    public TMP_Text detText;//卡牌介绍
    public Image detImage;//卡牌大图
    public CollectList colList;
    private List<string> monNames;
    public Sprite defSpr;//默认图标

    private void Awake()
    {
        instance = this;
        lastBtn = GameObject.Find("Last").GetComponent<Button>();
        nextBtn = GameObject.Find("Next").GetComponent<Button>();
        closeBtn= GameObject.Find("Close").GetComponent<Button>();
        pageText= GameObject.Find("Page").GetComponent<Text>();
        monNames = new List<string>(GameManager.monDataDic.Keys);
        CollectList.cells = new List<CollectCell>();
        colList.GetComponentsInChildren(CollectList.cells);
        totalPage = Mathf.CeilToInt((float)monNames.Count / CollectList.cells.Count);
        detText.text = "";
        ShowFirstPage();
        lastBtn.onClick.AddListener(OnLastBtn);
        nextBtn.onClick.AddListener(OnNextBtn);
        closeBtn.onClick.AddListener(OnClose);
        SoundManager.PlayBGM(SoundManager.instance.bgmGall);
    }
    private void ShowFirstPage()
    {
        Page = 1;//设置页数
        foreach (var cell in CollectList.cells)//先隐藏所有Cell
        {
            cell.gameObject.SetActive(false);
        }
        for (int i = 0; i < CollectList.cells.Count; i++)
        {
            if (i >= monNames.Count)//如果已显示完所有怪兽图
                break;
            CollectList.cells[i].gameObject.SetActive(true);
            CollectList.cells[i].Set(monNames[i]);
        }
        lastBtn.gameObject.SetActive(false);
        if(totalPage<=1)
        { nextBtn.gameObject.SetActive(false); }
    }
    void OnLastBtn()
    {
        Page--;
        nextBtn.gameObject.SetActive(true);
        int ind;
        for (int i = 0; i < CollectList.cells.Count; i++)
        {
            ind = (page - 1) * CollectList.cells.Count + i;
            CollectList.cells[i].gameObject.SetActive(true);
            CollectList.cells[i].Set(monNames[ind]);
        }
        if (page<=1)
        { lastBtn.gameObject.SetActive(false); }
    }
    void OnNextBtn()
    {
        Page++;
        lastBtn.gameObject.SetActive(true);
        foreach (var cell in CollectList.cells)//先隐藏所有Cell
        {
            cell.gameObject.SetActive(false);
        }
        int ind;
        for (int i = 0; i < CollectList.cells.Count; i++)
        {
            ind = (page - 1) * CollectList.cells.Count + i;
            if (ind >= monNames.Count)//如果已显示完所有怪兽图
                break;
            CollectList.cells[i].gameObject.SetActive(true);
            CollectList.cells[i].Set(monNames[ind]);
        }
        if (Page>=totalPage)
        { nextBtn.gameObject.SetActive(false); }
    }
    void OnClose()
    {
        SceneManager.LoadScene("mainMenu");
    }
}
