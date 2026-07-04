using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HighlightingSystem;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SelectManager : MonoBehaviour//选择阵营
{
    public static SelectManager instance;
    public static List<GroupSelect> groupSelects;
    public static Button readyBtn;
    public static AsSelect asSelect;
    public static HSSelect hsSelect;
    public static AsList asList;//在AsList脚本里给该变量赋值
    public static Text infoText;

    private void Awake()
    {
        instance = this;
        if (My.ident != Identity.Null)
        {
            gameObject.SetActive(false);
            return;
        }
        readyBtn = GameObject.Find("Canvas/Ready").GetComponent<Button>();
        asSelect = GameObject.Find("AsSelect").GetComponent<AsSelect>();
        hsSelect = GameObject.Find("HSSelect").GetComponent<HSSelect>();
        infoText = GameObject.Find("InfoText").GetComponent<Text>();
        readyBtn.onClick.AddListener(OnReadyClick);
        infoText.text = "请选择你的阵营搭配".Trans();
        SelMark();
        SoundManager.PlayBGM(SoundManager.instance.bgmSel);
    }
    private void Start()
    {
        groupSelects = new List<GroupSelect>();
        GroupSelect[] selects=FindObjectsOfType<GroupSelect>();
        foreach (GroupSelect select in selects)
        {
            groupSelects.Add(select);
        }
        if (My.MyGroup != Group.NoGroup)
        { 
            SetGroupSprites();
            asSelect.Group = My.MyGroup;
        }
    }
    public static void SetGroupSprites()//选中阵营时的醒目效果
    {
        foreach (var item in groupSelects)
        {
            if(item.group==My.MyGroup)
            {
                item.gameObject.GetComponent<RectTransform>().localScale = new Vector3(1.3f,1.3f,1);
            }
            else
            {
                item.gameObject.GetComponent<RectTransform>().localScale = new Vector3(0.8f, 0.8f, 1);
            }
        }
    }
    public static void ResetGS()
    {
        foreach (var item in groupSelects)
        {
            item.gameObject.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
        }
    }
    public static void SelMark()
    {
        SoundManager.PlaySE(SoundManager.instance.selSE);
        GameManager.tipMark.gameObject.SetActive(true);
        GameManager.tipMark.transform.position = Camera.main.WorldToScreenPoint(Vector2.zero);
        GameManager.tipMark.rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 300);
        GameManager.tipMark.rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 100);
        GameManager.tipMark.transform.localScale = new Vector2(0.2f, 0.2f);
        GameManager.tipMark.ima.color = new Color(1, 1, 1, 1);
        if (My.ident == Identity.Null)
        {
            GameManager.tipMark.text.text = "设定阵容".Trans();
        }
        else if (My.ident == Identity.Pract)
        {
            if (My.pos == 1)
            { GameManager.tipMark.text.text = "玩家1选择".Trans(); }
            else
            { GameManager.tipMark.text.text = "玩家2选择".Trans(); }
        }
        GameManager.tipMarkSeq.Kill();
        GameManager.tipMarkSeq = DOTween.Sequence();
        GameManager.tipMarkSeq.Append(GameManager.tipMark.transform.DOScale(Vector2.one, 0.5f));
        GameManager.tipMarkSeq.AppendInterval(1f);
        GameManager.tipMarkSeq.AppendCallback
            (
            () => GameManager.tipMark.gameObject.SetActive(false)
            );
    }
    public void OnReadyClick()
    {
        if (My.selGroup == Group.NoGroup)
        { GameManager.expPanel1.Warn("还未设定好阵容".Trans()); return; }
        foreach (GroupSelect select in groupSelects)
        {
            select.gameObject.GetComponent<Button>().interactable = false;
        }
        readyBtn.interactable = false;
        HSSelect.upBtn.interactable = false;
        HSSelect.downBtn.interactable = false;
        if (GameManager.GetLastSceName(2) == "room")
        { SceneManager.LoadScene("room"); }
        else if (GameManager.GetLastSceName(2) == "mainMenu")//在非联机模式下选择完毕后返回主菜单
        { SceneManager.LoadScene("mainMenu"); }
    }
}
