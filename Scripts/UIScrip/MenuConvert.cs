using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuConvert : MonoBehaviour//在主菜单场景使用
{
    public List<Button> showBtns;
    [Space()]
    public GameObject toPanel;//需要弹出的窗口

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }
    void OnClick()
    {
        if (showBtns != null && showBtns.Count > 0)
        {
            Button[] btns = MenuManager.instance.leftPan.GetComponentsInChildren<Button>();
            for (int i = 0; i < btns.Length; i++)
            {
                btns[i].transform.SetParent(null);
                btns[i].gameObject.SetActive(false);
            }
            for (int i = 0; i < showBtns.Count; i++)
            {
                showBtns[i].transform.SetParent(MenuManager.instance.leftPan.transform.Find("BtnList"));
                showBtns[i].gameObject.SetActive(true);
            }
        }
        else if(showBtns.Count == 0)
        {
            Button[] btns = MenuManager.instance.leftPan.GetComponentsInChildren<Button>();
            for (int i = 0; i < btns.Length; i++)
            {
                btns[i].transform.SetParent(null);
                btns[i].gameObject.SetActive(false);
            }
        }
        foreach (Transform chTf in MenuManager.instance.rightPan.transform)
        {
            ExitPan(chTf.gameObject);
        }
        if (toPanel != null)
        { ShowPan(toPanel); }
        MenuSet set = new MenuSet { btns = showBtns, pan = toPanel };
        MenuReturn.OnEnterSet(set);
    }
    public static void ExitPan(GameObject pan)
    {
        pan.SetActive(false);
        pan.transform.SetParent(null);
    }
    public static void ShowPan(GameObject pan)
    {
        pan.SetActive(true);
        pan.transform.SetParent(MenuManager.instance.rightPan.transform);
        pan.transform.localPosition = Vector3.zero;
    }
}
