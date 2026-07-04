using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EdShop : MonoBehaviour
{
    public static EdShop instance;
    public static Text moneyText;
    public static Button closeBtn;
    public static Transform sellParent;
    public GameObject sellerPref;
    public Queue<EdSeller> sellQue;
    public List<EdSeller> actSellList;//激活的seller存在这里

    private void Awake()
    {
        instance = this;
        actSellList = new List<EdSeller>();
        moneyText=transform.Find("MoneyBack/Text").GetComponent<Text>();
        closeBtn = transform.Find("Close").GetComponent<Button>();
        sellParent = transform.Find("List/Viewport/Content");
        closeBtn.onClick.AddListener(OnClose);
        InitSeller(4);
    }
    private void OnEnable()
    {
        moneyText.text = EndlessManager.money.ToString();
        List<EdItem> selEdS = new List<EdItem>();
        foreach (var ed in GameManager.edItemDic.Values)
        {
            if(ed.sellCount>0)
            {
                selEdS.Add(ed.EdItem);
            }
        }
        for (int i = 0; i < selEdS.Count; i++)
        {
            while (actSellList[i] == null)//其实这里用if也可以
            {
                actSellList.Add(GetSeller());
            }
            actSellList[i].Set(selEdS[i]);
        }
        for (int i = selEdS.Count; i < actSellList.Count; i++)//隐藏掉多余的seller
        {
            RecySeller(actSellList[i]);
        }
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
        EndlessManager.btnsPan.SetActive(true);
    }
    private void InitSeller(int InitCount)
    {
        if (sellQue == null)
        { sellQue = new Queue<EdSeller>(); }
        else
        {
            int count = sellQue.Count;
            for (int i = 0; i < count; i++)
            {
                EdSeller sl = sellQue.Dequeue();
                Destroy(sl.gameObject);
            }
        }
        for (int i = 0; i < InitCount; i++)//根据设定的初始数量来生成初始对象
        {
            EdSeller seller = Instantiate(sellerPref).GetComponent<EdSeller>();
            seller.transform.SetParent(sellParent);
            seller.gameObject.SetActive(false);
            sellQue.Enqueue(seller);
        }
    }
    public EdSeller GetSeller()
    {
        EdSeller seller;
        if (sellQue.Count > 0)//从池里取出
        {
            seller = sellQue.Dequeue();
            seller.gameObject.SetActive(true);
        }
        else//生成新的对象
        {
            seller = Instantiate(sellerPref).GetComponent<EdSeller>();
            seller.transform.SetParent(sellParent);
        }
        return seller;
    }
    public void RecySeller(EdSeller sel)
    {
        sel.gameObject.SetActive(false);
        sellQue.Enqueue(sel);
    }
}
