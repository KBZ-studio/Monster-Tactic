using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EdUseBtn : MonoBehaviour
{
    public static EdUseBtn instance;
    public Button btn;

    private void Awake()
    {
        instance = this;
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        Bag.itemOper.SetActive(false);
        GameManager.edItemDic[Bag.selectItem].Use();
    }
}
