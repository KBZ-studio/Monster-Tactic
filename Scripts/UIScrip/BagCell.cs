using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BagCell : MonoBehaviour, IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler
{
    public EdItem item;//当前物品
    public int count;
    public Image image;//物品图片
    public Text countText;

    private void Awake()
    {
        image = transform.Find("ItemIma").GetComponent<Image>();
        countText = transform.Find("Amount").GetComponent<Text>();
    }
    public void SetItem(EdItem edItem)
    {
        item = edItem;
        count = Bag.bagItemDic[edItem];
        countText.text = count.ToString();
        image.sprite = GameManager.edItemSprDic[item];
    }
    public void SetEmpty()//当该格没有item时的设置
    {
        item = EdItem.Null;
        image.sprite = null;
        countText.text = "";
    }
    public void OnPointerClick(PointerEventData eventData)//点击该cell时触发的效果,判断是否弹出操作栏，操作栏有哪些按钮
    {
        if (item == EdItem.Null)
            return;
        //如果每一层只允许使用1次，也在这里判断
        Bag.itemOper.SetActive(true);
        Bag.selectItem = item;
        EdUseBtn.instance.gameObject.SetActive(true);
        EdDiscardBtn.instance.gameObject.SetActive(false);
        if (GameManager.edItemDic[item].type==EdItemType.Trophies)//护符类不能使用，可以丢弃
        {
            EdUseBtn.instance.gameObject.SetActive(false);
            EdDiscardBtn.instance.gameObject.SetActive(true);
        }
        if(GameManager.edItemDic[item].CanUse())
        { EdUseBtn.instance.btn.interactable = true; }
        else//如果不满足使用条件
        { EdUseBtn.instance.btn.interactable = false; }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == EdItem.Null)
            return;
        string s = GameManager.edItemDic[item].Intro();
        EndlessManager.ShowLog(s);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        EndlessManager.logPan.SetActive(false);
    }
}
