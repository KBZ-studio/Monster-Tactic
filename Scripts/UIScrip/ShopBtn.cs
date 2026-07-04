using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopBtn : MonoBehaviour
{
    public Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClick);
    }
    void OnClick()
    {
        if (!DuelManager.MyTurn)//对方回合不能打开
            return;
        DuelManager.instance.RightClick();
        DuelManager.instance.shopPanel.SetActive(!DuelManager.instance.shopPanel.activeInHierarchy);//激活/关闭面板
    }
}
