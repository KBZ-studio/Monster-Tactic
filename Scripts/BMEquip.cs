using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BMEquip
{
    private BattleMonster bm;
    private Item item;
    private SpriteRenderer sprRen;

    public Item Item
    {
        get { return item; }
        set
        {
            item = value;
            if(item==Item.Null)
            {
                sprRen.sprite = null;
                return;
            }
            sprRen.sprite = GameManager.itemSprDic[item].sprU;
            //自动缩放
            float sizeX = 0.35f;
            float sizeY = 0.35f;
            float xSca = sizeX / sprRen.sprite.bounds.size.x;
            float ySca = sizeY / sprRen.sprite.bounds.size.y;
            sprRen.transform.localScale = new Vector2(xSca, ySca);
            sprRen.transform.GetComponent<BoxCollider2D>().size = new Vector2(4f, 4f);//重新设置Col大小
            GameManager.itemDic[item].ConsumEffect(bm);
            bm.SetHpText();
        }
    }
    public BMEquip(SpriteRenderer spriteRen, BattleMonster battleMonster)
    {
        item = Item.Null;
        sprRen = spriteRen;
        bm = battleMonster;
        spriteRen.GetComponent<EquipSpr>().bmEquip = this;
    }

    public void SyncEquip(Item it)//同步战况时使用
    {
        item = it;
        if (item == Item.Null)
        {
            sprRen.sprite = null;
            return;
        }
        sprRen.sprite = GameManager.itemSprDic[item].sprU;
        //自动缩放
        float sizeX = 0.35f;
        float sizeY = 0.35f;
        float xSca = sizeX / sprRen.sprite.bounds.size.x;
        float ySca = sizeY / sprRen.sprite.bounds.size.y;
        sprRen.transform.localScale = new Vector2(xSca, ySca);
        bm.SetHpText();
    }
}
