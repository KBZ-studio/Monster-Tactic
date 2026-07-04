using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SurrendBtn : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button btn;
    private void Awake()
    {
        btn = GetComponent<Button>();
    }
    private void Start()
    {
        btn.onClick.AddListener(OnClick);
    }
    private void OnEnable()
    {
        if (DuelManager.roundCount - TieBtn.tieRound < 1)//求和的回合不能投降
        {
            btn.interactable = false;
        }
        else
        { btn.interactable = true; }
    }
    private void OnClick()
    {
        DuelManager.selectMonster = null;
        DuelManager.MyHome.frameRen.material = GameManager.instance.sprDefMat;
        DuelManager.instance.homePanel.SetActive(false);
        GameManager.askPanel.gameObject.SetActive(true);
        GameManager.askPanel.SetPan("投降询问".Trans(), YesClick, NoClick);
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        string s = "直接输掉游戏".Trans();
        DuelManager.SetInfoText(s);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        
    }
    private void YesClick()
    {
        MsgCompro msgCompro = new MsgCompro { tie = false };
        GameManager.SendMsg(msgCompro);
        GameManager.askPanel.gameObject.SetActive(false);
        DuelManager.GameOver(-1, delay: false);
    }
    private void NoClick()
    {
        GameManager.askPanel.gameObject.SetActive(false);
    }
}
