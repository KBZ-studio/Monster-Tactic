using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Stock : MonoBehaviour, IPointerEnterHandler
{
    private Item item;
    public Item Item
    {
        get { return item; }
        set
        {
            item = value;
            if (item == Item.Null)
            {
                image.sprite = GameManager.instance.emptySprite;
                useBtn.interactable = false;
                insertBtn.interactable = false;
            }
            else
            {
                image.sprite = GameManager.itemSprDic[item].spr;
                useBtn.interactable = true;
                insertBtn.interactable = true;
            }
        }
    }
    public Image image;
    public Button useBtn;//使用道具
    public Button insertBtn;//放入合成炉
    public static InventPan inventPan;

    private void Awake()
    {
        image = transform.GetComponentInChildren<Image>();
        useBtn = transform.Find("UseBtn").GetComponent<Button>();
        insertBtn = transform.Find("InsertBtn").GetComponent<Button>();
        useBtn.onClick.AddListener(OnUseClick);
        insertBtn.onClick.AddListener(OnInsertClick);
    }
    void OnUseClick()
    {
        //判断使用机会
        if (DuelManager.useCount<1)
        {
            DuelManager.Display1("本回合不能再使用了".Trans(), Color.black, Vector2.zero);
            return;
        }
        //关闭inventPan
        inventPan.gameObject.SetActive(false);
        //赋值selectItem
        DuelManager.selectItem = Item;
        //判断BMS是否符合条件
        foreach (BattleMonster bm in DuelManager.battleMonsters)
        {
            if (!GameManager.itemDic[Item].CanUse(bm))
            {
                bm.SetInter(false);
            }
        }
        GameManager.SetImCursor();
    }
    void OnInsertClick()
    {
        //若合成炉有空位，将合成炉中的其中一个空Item设为此item
        foreach (var ele in InventPan.eleItems)
        {
            if(ele.Item==Item)//若已经放入则不能再放入
            {
                break;
            }
            if (ele.Item == Item.Null)
            {
                ele.Item = Item;
                break;
            }
        }
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        if (Item == Item.Null)
            return;
        inventPan.desText.SetTmpText(GameManager.itemDic[Item].Intro());
    }
}
