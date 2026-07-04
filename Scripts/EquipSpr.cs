using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipSpr : MonoBehaviour///挂在怪兽装备图上
{
    public BMEquip bmEquip;

    private void OnMouseEnter()//显示装备说明
    {
        if (bmEquip == null)
            return;
        if (bmEquip.Item == Item.Null)
            return;
        string s = GameManager.itemDic[bmEquip.Item].Intro();
        DuelManager.SetInfoText(s);
    }
    private void OnMouseExit()
    {
        
    }
}
