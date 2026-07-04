using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bag : MonoBehaviour
{
    public static Bag instance;
    private static int page;
    private static int totalPage;
    public static Button lastBtn;
    public static Button nextBtn;
    public static Button closeBtn;
    public static Text moneyText;
    public static List<BagCell> cells;
    public static Dictionary<EdItem, int> bagItemDic;//背包物品和持有数
    public static List<EdItem> itemList;//背包物品
    public static GameObject itemOper;//物品操作面板
    public static EdItem selectItem;//正在操作的物品

    private void Awake()
    {
        instance = this;
        itemOper = GameObject.Find("ItemOper");
        lastBtn = transform.Find("Last").GetComponent<Button>();
        nextBtn = transform.Find("Next").GetComponent<Button>();
        closeBtn= transform.Find("Close").GetComponent<Button>();
        moneyText = transform.Find("MoneyBack/Text").GetComponent<Text>();
        GetComponentsInChildren<BagCell>(cells);
        lastBtn.onClick.AddListener(OnLastBtn);
        nextBtn.onClick.AddListener(OnNextBtn);
        closeBtn.onClick.AddListener(OnClose);
    }
    private void OnEnable()
    {
        moneyText.text = EndlessManager.money.ToString();
        selectItem = EdItem.Null;
        itemList = new List<EdItem>(bagItemDic.Keys);
        totalPage = Mathf.Max(1, Mathf.CeilToInt((float)bagItemDic.Count / cells.Count));
        ShowFirstPage();
    }
    private static void ShowFirstPage()
    {
        page = 1;//设置页数
        foreach (var cell in cells)//先隐藏所有Cell的物品图和数量Text
        {
            cell.SetEmpty();
        }
        //遍历持有的物品并显示
        for (int i = 0; i < cells.Count; i++)
        {
            if (i >= bagItemDic.Count)//如果已显示完所有物品
                break;
            cells[i].SetItem(itemList[i]);
        }
        lastBtn.gameObject.SetActive(false);
        if (totalPage <= 1)
        { nextBtn.gameObject.SetActive(false); }
    }
    private void OnLastBtn()
    {
        page--;
        nextBtn.gameObject.SetActive(true);
        int ind;
        for (int i = 0; i < cells.Count; i++)
        {
            ind = (page - 1) * cells.Count + i;
            cells[i].SetItem(itemList[ind]);
        }
        if (page <= 1)
        { lastBtn.gameObject.SetActive(false); }
    }
    private void OnNextBtn()
    {
        page++;
        lastBtn.gameObject.SetActive(true);
        foreach (var cell in cells)
        {
            cell.SetEmpty();
        }
        int ind;
        for (int i = 0; i < cells.Count; i++)
        {
            ind = (page - 1) * cells.Count + i;
            if (ind >= itemList.Count)//如果已显示完所有怪兽图
                break;
            cells[i].SetItem(itemList[ind]);
        }
        if (page >= totalPage)
        { nextBtn.gameObject.SetActive(false); }
    }
    private static void GoToPage(int pg)
    {
        if (pg < 1 || pg > totalPage)
            return;
        page = pg;
        foreach (var cell in cells)
        {
            cell.SetEmpty();
        }
        int ind;
        for (int i = 0; i < cells.Count; i++)
        {
            ind = (page - 1) * cells.Count + i;
            if (ind >= itemList.Count)//如果已显示完所有怪兽图
                break;
            cells[i].SetItem(itemList[ind]);
        }
        if(page==1)
        { lastBtn.gameObject.SetActive(false); }
        else
        { lastBtn.gameObject.SetActive(true); }
        if (page >= totalPage)
        { nextBtn.gameObject.SetActive(false); }
        else
        { nextBtn.gameObject.SetActive(true); }
    }
    private void OnClose()
    {
        itemOper.SetActive(false);
        gameObject.SetActive(false);
        EndlessManager.btnsPan.SetActive(true);
    }
    public static void RefBag()//当某些物品用完之后刷新背包显示的方法
    {
        if (instance.gameObject.activeInHierarchy == false)//如果背包是关闭的
            return;
        itemList = new List<EdItem>(bagItemDic.Keys);
        if(itemList.Count<=cells.Count*(page-1))//如果当前页为空
        {
            totalPage = Mathf.Max(1, Mathf.CeilToInt((float)bagItemDic.Count / cells.Count));
            GoToPage(totalPage);//跳转到末页
        }
        else
        {
            GoToPage(page);//重新显示当前页的内容
        }
    }
}
