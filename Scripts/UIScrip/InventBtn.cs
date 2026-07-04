using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventBtn : MonoBehaviour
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
        DuelManager.instance.inventPanel.SetActive(!DuelManager.instance.inventPanel.activeInHierarchy);
    }
}
