using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EdSeller : MonoBehaviour, IPointerClickHandler
{
    private EdItem item;
    private int count;//剩余可买数
    private Image itemIma;
    private Text countText;
    private Text priceText;

    private void Awake()
    {
        itemIma= transform.Find("ItemIma").GetComponent<Image>();
        countText= transform.Find("Count").GetComponent<Text>();
        priceText = transform.Find("Price/Text").GetComponent<Text>();
    }
    public void Set(EdItem edItem)
    {
        item = edItem;
        countText.gameObject.SetActive(true);
        priceText.gameObject.SetActive(true);
        count = GameManager.edItemDic[edItem].sellCount;
        countText.text = count.ToString();
        priceText.text = GameManager.edItemDic[edItem].price.ToString();
        itemIma.sprite = GameManager.edItemSprDic[edItem];
    }
    public void Clear()
    {
        item = EdItem.Null;
        countText.gameObject.SetActive(false);
        priceText.gameObject.SetActive(false);
        itemIma.sprite = null;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (item == EdItem.Null)
            return;
        GameObject clickedObj = eventData.pointerCurrentRaycast.gameObject;
        if (clickedObj != null && clickedObj.name == "ItemIma")//只有点击物品图片区域才会有反应
        {
            if (Bag.bagItemDic.ContainsKey(item) && Bag.bagItemDic[item] > 0)
            { Bag.bagItemDic[item]++; }
            else
            { Bag.bagItemDic[item] = 1; }
            count--;
            countText.text = count.ToString();
            EndlessManager.money -= GameManager.edItemDic[item].price;
            EdShop.moneyText.text = EndlessManager.money.ToString();
            if(count<=0)//如果卖完
            {
                Clear();
            }
            VfxSfx();
        }
    }
    private void VfxSfx()//购买时的特效
    {

    }
}
