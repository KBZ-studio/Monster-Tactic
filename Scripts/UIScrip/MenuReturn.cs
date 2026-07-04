using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MenuReturn : MonoBehaviour
{
    public static List<MenuSet> menuSets;

    private void Awake()
    {
        menuSets = new List<MenuSet>();
        GetComponent<Button>().onClick.AddListener(OnClick);
    }
    private void Start()
    {
        Button[] startBtns = MenuManager.instance.leftPan.transform.Find("BtnList").GetComponentsInChildren<Button>();
        List<Button> sBtnList = startBtns.ToList();
        MenuSet startSet = new MenuSet { btns = sBtnList };
        startSet.pan = MenuManager.instance.rightPan.transform.Find("StartPan").gameObject;
        menuSets.Add(startSet);
    }
    public static void OnClick()
    {
        ShowSet(menuSets.Count - 2);//打开倒数第二个MenuSet
    }
    public static void OnEnterSet(MenuSet set)
    {
        if (set.btns == null || set.btns.Count == 0)
            return;
        for (int i = 0; i < menuSets.Count; i++)
        {
            if (set.btns.SequenceEqual(menuSets[i].btns))
            {
                for (int j = menuSets.Count - 1; j >= 0; j--)//如果该Set之前已存在，则删掉后面的set
                {
                    if (j > i)
                    { menuSets.RemoveAt(j); }
                }
                return;
            }
        }
        menuSets.Add(set);//如果该Set之前不存在，则加入
    }
    public static void ShowSet(int ind)
    {
        if (menuSets[ind].btns != null && menuSets[ind].btns.Count > 0)
        {
            Button[] btns = MenuManager.instance.leftPan.GetComponentsInChildren<Button>();
            for (int i = 0; i < btns.Length; i++)
            {
                btns[i].transform.SetParent(null);
                btns[i].gameObject.SetActive(false);
            }
            for (int i = 0; i < menuSets[ind].btns.Count; i++)
            {
                menuSets[ind].btns[i].transform.SetParent(MenuManager.instance.leftPan.transform.Find("BtnList"));
                menuSets[ind].btns[i].gameObject.SetActive(true);
            }
        }
        foreach (Transform chTf in MenuManager.instance.rightPan.transform)
        {
            MenuConvert.ExitPan(chTf.gameObject);
        }
        if (menuSets[ind].pan != null)
        { MenuConvert.ShowPan(menuSets[ind].pan); }
        OnEnterSet(menuSets[ind]);
    }
}
[Serializable]
public struct MenuSet
{
    public List<Button> btns;
    public GameObject pan;
}
