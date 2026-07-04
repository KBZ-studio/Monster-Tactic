using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventPan : MonoBehaviour
{
    public static InventPan instance;
    public static List<Stock> stocks;
    public static List<EleItem> eleItems;
    public static Button combBtn;
    public static Button exitBtn;
    public static Button clearEleBtn;
    public TMP_Text desText;

    private void Awake()
    {
        //获取引用
        instance = this;
        stocks = new List<Stock>();
        eleItems = new List<EleItem>();
        transform.GetComponentsInChildren<Stock>(stocks);
        transform.GetComponentsInChildren<EleItem>(eleItems);
        desText = transform.Find("Descrip").GetComponentInChildren<TMP_Text>();
        combBtn = transform.Find("CombBtn").GetComponent<Button>();
        exitBtn = transform.Find("ExitBtn").GetComponent<Button>();
        clearEleBtn = transform.Find("ClearEleBtn").GetComponent<Button>();
        Stock.inventPan = this;
        //绑定OnClick
        combBtn.onClick.AddListener(OnCombClick);
        exitBtn.onClick.AddListener(OnExitClick);
        clearEleBtn.onClick.AddListener(OnClearClick);
    }
    private void OnEnable()
    {
        SetContent();
        desText.text = null;
    }
    public static void SetContent()
    {
        //设置两个LIst里的内容
        foreach (var st in stocks)
        {
            st.Item = Item.Null;
        }
        for (int i = 0; i < DuelManager.MyStocks.Count; i++)
        {
            stocks[i].Item = DuelManager.MyStocks[i];
        }
        foreach (var ele in eleItems)
        {
            ele.Item = Item.Null;
        }
    }
    void OnCombClick()
    {
        //判断合成炉里是否有两个物品
        int eleNum = 0;
        foreach (var ele in eleItems)
        {
            if(ele.Item!=Item.Null)
            { eleNum++; }    
        }
        if(eleNum<2)
        {
            return;
        }
        //判断合成炉里的物品是否满足任一组合物品
        Item canCombItem = Item.Null;
        foreach (var item in GameManager.itemDic.Keys)
        {
            if (item == Item.Null)
                continue;
            if (GameManager.itemDic[item].type==ItemType.Comb)
            {
                int num = 0;
                foreach (var needEle in GameManager.itemDic[item].fusElements)
                {
                    foreach (var ele in eleItems)
                    {
                        if (ele.Item == needEle)
                        { num++; }
                    }
                }
                if (num == GameManager.itemDic[item].fusElements.Count)
                { 
                    canCombItem = item;
                    break;
                }
            }
        }
        if(canCombItem == Item.Null)
        {
            DuelManager.Display1("无法合成".Trans(), Color.black, Vector2.zero);
            return;
        }
        GameManager.combNoteDic[canCombItem] = true;
        foreach (var ele in eleItems)
        {
            ele.Item = Item.Null;
        }
        DuelBehav db = new DuelBehav { behType = BehType.Get, item = canCombItem, pos = My.pos };
        DuelManager.tape.dbTape.Add(db);
        if (My.ident==Identity.Duelist)
        {
            //发送Msg
            MsgItComb msgItComb = new MsgItComb { item = canCombItem };
            GameManager.SendMsg(msgItComb);
        }
    }
    void OnClearClick()
    {
        foreach (var ele in eleItems)
        {
            ele.Item = Item.Null;
        }
    }
    void OnExitClick()
    {
        gameObject.SetActive(false);
    }
}
