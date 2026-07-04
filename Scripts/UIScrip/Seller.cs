using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Seller : MonoBehaviour
{
    private Item item;
    public Item Item
    {
        get { return item; }
        set
        {
            item = value;
            if(item==Item.Null)
            {
                image.sprite = GameManager.instance.emptySprite;
                priceText.text = null;
                desText.text = null;
                buyBtn.interactable = false;
            }
            else
            {
                image.sprite = GameManager.itemSprDic[item].spr;
                priceText.text = GameManager.itemDic[item].price.ToString();
                desText.SetTmpText(GameManager.itemDic[Item].Intro());
                buyBtn.interactable = true;
            }
        }
    }
    public Image image;
    public Image animIma;
    public Button buyBtn;
    public Text priceText;
    public TMP_Text desText;

    private void Awake()
    {
        image = transform.Find("Image").GetComponentInChildren<Image>();
        animIma = transform.Find("AnimImage").GetComponent<Image>();
        priceText= transform.Find("Price").GetComponentInChildren<Text>();
        desText = transform.Find("Descrip").GetComponentInChildren<TMP_Text>();
        buyBtn = transform.GetComponentInChildren<Button>();
        buyBtn.onClick.AddListener(OnBuyClick);
    }
    void OnBuyClick()
    {
        //判断金币、购买次数、仓库空位
        if (DuelManager.MyCash < GameManager.itemDic[Item].price)
        {
            DuelManager.Display1("金币不足".Trans(), Color.black, Vector2.zero);
            return;
        }
        if (DuelManager.buyCount < 1)
        {
            DuelManager.Display1("本回合不能再购买了".Trans(), Color.black, Vector2.zero);
            return;
        }
        if (DuelManager.MyStocks.Count >= DuelConfig.maxInventItem)
        {
            DuelManager.Display1("仓库已满".Trans(), Color.black, Vector2.zero);
            return;
        }
        //购买次数-1
        DuelManager.buyCount--;
        DuelBehav db = new DuelBehav { behType = BehType.Get, item = Item, pos = My.pos };
        DuelManager.tape.dbTape.Add(db);
        if (My.ident == Identity.Duelist)
        {
            //发送Msg
            MsgItBuy msgItBuy = new MsgItBuy { item = Item };
            GameManager.SendMsg(msgItBuy);
        }
        //同步Item
        Item = Item.Null;
    }
}
