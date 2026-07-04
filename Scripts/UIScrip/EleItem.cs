using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EleItem : MonoBehaviour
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
            }
            else
            {
                image.sprite = GameManager.itemSprDic[item].spr;
            }
        }
    }
    public Image image;

    private void Awake()
    {
        image = transform.GetComponentInChildren<Image>();
    }
}
