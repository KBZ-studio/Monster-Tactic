using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TieBtn : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler
{
    public static float tieRound;
    private Button btn;
    private void Awake()
    {
        btn = GetComponent<Button>();
        if(My.ident!=Identity.Duelist)
        {
            gameObject.SetActive(false);
        }
        tieRound = -1;
    }
    private void Start()
    {
        btn.onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        if(DuelManager.roundCount-tieRound<5)
        {
            DuelManager.Display1("求和间隔太短".Trans(), Color.black, Vector2.zero);
            return;
        }
        DuelManager.selectMonster = null;
        DuelManager.MyHome.frameRen.material = GameManager.instance.sprDefMat;
        DuelManager.instance.homePanel.SetActive(false);
        GameManager.askPanel.gameObject.SetActive(true);
        GameManager.askPanel.SetPan("求和询问A".Trans(), YesClick, NoClick);
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        string s = "每5回合可以申请1次求和".Trans();
        DuelManager.SetInfoText(s);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        
    }
    private static void YesClick()
    {
        MsgCompro msgCompro = new MsgCompro { tie = true };
        GameManager.SendMsg(msgCompro);
        tieRound = DuelManager.roundCount;
        GameManager.askPanel.gameObject.SetActive(false);
    }
    public static void NoClick()
    {
        GameManager.askPanel.gameObject.SetActive(false);
    }
    public static void AnsYesClick()
    {
        MsgCompro msgCompro = new MsgCompro { tie = true,answer=true };
        GameManager.SendMsg(msgCompro);
        GameManager.askPanel.gameObject.SetActive(false);
        DuelManager.GameOver(0, delay: false);
    }
}
