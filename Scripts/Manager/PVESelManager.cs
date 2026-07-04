using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HighlightingSystem;
using UnityEngine.SceneManagement;

public class PVESelManager : MonoBehaviour
{
    public static PVESelManager instance;

    private void Awake()
    {
        instance = this;
        if (My.ident != Identity.PVE)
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
        SelectManager.SelMark();
        SoundManager.PlayBGM(SoundManager.instance.bgmSel);
        List<Item> radList = GameManager.RandomItem();
        GameManager.InitMarket(radList);
    }
    private void Start()
    {
        if (My.ident != Identity.PVE)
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
        My.firstPosition = Random.Range(1, 3);
        List<Group> grList = new List<Group>();//电脑可选的阵营
        foreach (var gd in GameManager.instance.groupList.groups)
        {
            if (gd.type == GroupType.Normal)//如果是正常的可选阵营
            { grList.Add(gd.group); }
        }
        int r1 = Random.Range(0, grList.Count);
        My.OppGroup = grList[r1];//随机选择电脑的阵营
        My.OppHomeSki = HomeSkill.Impact;//电脑基地技能都选对攻
        My.OppAsName = "无人车";//电脑外援都选无人车
        My.OppAI = true;//开启AI
        SceneManager.LoadScene("duel");
    }
}
