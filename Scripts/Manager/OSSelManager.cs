using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HighlightingSystem;
using UnityEngine.SceneManagement;

public class OSSelManager : MonoBehaviour//同屏对战使用
{
    public static OSSelManager instance;

    private void Awake()
    {
        instance = this;
        if (My.ident != Identity.Pract)
        {
            gameObject.SetActive(false);
            return; 
        }
        SelectManager.readyBtn = GameObject.Find("Canvas/Ready").GetComponent<Button>();
        SelectManager.asSelect = GameObject.Find("AsSelect").GetComponent<AsSelect>();
        SelectManager.hsSelect = GameObject.Find("HSSelect").GetComponent<HSSelect>();
        SelectManager.infoText = GameObject.Find("InfoText").GetComponent<Text>();
        SelectManager.readyBtn.onClick.AddListener(OnReadyClick);
        SelectManager.infoText.text = "请选择你的阵营搭配";
        My.group1 = Group.NoGroup;
        My.group2 = Group.NoGroup;
        My.homeSki1 = HomeSkill.Null;
        My.homeSki2 = HomeSkill.Null;
        My.asName1 = "";
        My.asName2 = "";
        My.pos = 1;
        My.firstPosition = 1;
        SoundManager.PlayBGM(SoundManager.instance.bgmSel);
        List<Item> radList = GameManager.RandomItem();
        GameManager.InitMarket(radList);
        SelectManager.SelMark();
    }
    private void Start()
    {
        if (My.ident != Identity.Pract)
            return;
        SelectManager.groupSelects = new List<GroupSelect>();
        GroupSelect[] selects = FindObjectsOfType<GroupSelect>();
        foreach (GroupSelect select in selects)
        {
            SelectManager.groupSelects.Add(select);
        }
    }
    public void OnReadyClick()
    {
        if (My.MyGroup == Group.NoGroup)
            return;
        if (My.pos == 1)
        {
            My.pos += 1;//1号选完后变成2号玩家选择
            SelectManager.ResetGS();
            AsSelect.Reset();
            HSSelect.Reset();
            SelectManager.SelMark();
        }
        else
        {
            SceneManager.LoadScene("duel");
        }
    }
}
