using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HomeSkiBtn : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public static HomeSkiBtn instance;
    private Button btn;
    private Text text;
    private bool canUse = true;
    public HomeSkill HS
    {
        get 
        { 
            return My.MyHomeSki; 
        }
        set { My.MyHomeSki = value; }
    }

    void Awake()
    {
        if (My.ident == Identity.Spectator)
            return;
        instance = this;
        btn = GetComponent<Button>();
        text = GetComponentInChildren<Text>();
        btn.onClick.AddListener(OnClick);
    }
    void OnEnable()
    {
        if (My.ident == Identity.Spectator)
            return;
        if (HS == HomeSkill.Null)
            return;
        text.text = GameManager.homeSkiDic[HS].name.Trans();
        if (GameManager.homeSkiDic[HS].CanUse())//满足使用条件
        {
            btn.interactable = true;
            canUse = true;
        }
        else//不满足使用条件
        {
            btn.interactable = false;
            canUse = false;
        }
    }
    private void OnClick()
    {
        DuelManager.instance.homePanel.SetActive(false);
        DuelManager.homeSkill = HS;
        GameManager.homeSkiDic[HS].Init();
        GameManager.SetSkCursor();
    }
    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (canUse)
            return;
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        if (HS == HomeSkill.Null)
            return;
        string desKey = string.Format("词条*{0}*描述",GameManager.homeSkiDic[HS].name);
        string s = string.Format("{0} {1}{2}", desKey.Trans(),"消耗生命".Trans(), GameManager.homeSkiDic[HS].cost);
        DuelManager.SetInfoText(s);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        
    }
}
