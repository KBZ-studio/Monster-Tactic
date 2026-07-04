using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EdDiscardBtn : MonoBehaviour
{
    public static EdDiscardBtn instance;
    private Button btn;

    private void Awake()
    {
        instance = this;
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        Bag.itemOper.SetActive(false);
        GameManager.askPanel.gameObject.SetActive(true);
        GameManager.askPanel.SetPan("丢弃询问".Trans(), YesClick, NoClick);
    }
    private void YesClick()
    {
        Bag.bagItemDic.Remove(Bag.selectItem);
        Bag.RefBag();
        GameManager.askPanel.gameObject.SetActive(false);
    }
    private void NoClick()
    {
        GameManager.askPanel.gameObject.SetActive(false);
    }
}
