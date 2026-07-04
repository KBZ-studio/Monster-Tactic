using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HistoryBar : MonoBehaviour
{
    private DuelHistory history;
    private Text modeTxt;
    private Text dateTxt;
    private Text name1Txt;
    private Text name2Txt;
    private Text reult1Txt;
    private Text reult2Txt;
    private Image group1Img;
    private Image group2Img;

    private void Awake()
    {
        //Component不能在这里获取,会和SetDH冲突
    }
    public void SetDH(DuelHistory dh)
    {
        history = dh;
        SetComponent();
    }
    private void SetComponent()
    {
        modeTxt = transform.Find("Mode/Text").GetComponent<Text>();
        dateTxt = transform.Find("Date/Text").GetComponent<Text>();
        name1Txt = transform.Find("P1/Name/Text").GetComponent<Text>();
        name2Txt = transform.Find("P2/Name/Text").GetComponent<Text>();
        reult1Txt = transform.Find("P1/Result/Text").GetComponent<Text>();
        reult2Txt = transform.Find("P2/Result/Text").GetComponent<Text>();
        group1Img = transform.Find("P1/Group/Image").GetComponent<Image>();
        group2Img = transform.Find("P2/Group/Image").GetComponent<Image>();
        modeTxt.text = history.mode.ToString();
        dateTxt.text = history.date;
        name1Txt.text = history.name1;
        name2Txt.text = history.name2;
        if (history.winPos == 1)
        {
            reult1Txt.text = "win";
            reult2Txt.text = "";
        }
        else if (history.winPos == 2)
        {
            reult2Txt.text = "win";
            reult1Txt.text = "";
        }
        else if (history.winPos == 0)
        {
            reult1Txt.text = "draw";
            reult2Txt.text = "draw";
        }
        group1Img.sprite = GameManager.groupDic[history.group1].sprite;
        group2Img.sprite = GameManager.groupDic[history.group2].sprite;
    }
}
public class DuelHistory
{
    public DuelMode mode;
    public string date;
    public string name1;
    public string name2;
    public Group group1;
    public Group group2;
    public int winPos;

    public void Set(int result)
    {
        if (My.pos == 1)
        {
            name1 = My.name;
            name2 = My.OppName;
        }
        else
        {
            name2 = My.name;
            name1 = My.OppName;
        }
        switch (result)
        {
            case 1:
                winPos = My.pos == 1 ? 1 : 2;
                break;
            case -1:
                winPos = My.pos == 1 ? 2 : 1;
                break;
            case 0:
                winPos = 0;
                break;
            default:
                break;
        }
        mode = My.duelMode;
        group1 = My.group1;
        group2 = My.group2;
        date = DateTime.Now.ToString("yyyy/M/d/HH:mm");
    }
}
