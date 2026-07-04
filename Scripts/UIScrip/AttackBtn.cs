using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AttackBtn : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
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
    private void OnClick()
    {
        DuelManager.instance.operPanel.SetActive(false);
        DuelManager.skill = Skill.Attack;
        GameManager.skillDic[Skill.Attack].Init();
        GameManager.SetAtkCursor();
    }
    private void OnEnable()
    {
        if (DuelManager.selectMonster == null)
            return;
        foreach (var bmSt in DuelManager.selectMonster.bmSts)
        {
            if (GameManager.stateDic[bmSt.State].offAttack)
            {
                btn.interactable = false;
                return;
            }
        }
        if (DuelManager.selectMonster.ActCount<1)
        {
            btn.interactable = false;
        }
        else
        { btn.interactable = true; }
        //判断是否还剩行动机会，如果不剩则取消按钮交互，如果剩则激活
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (DuelManager.selectMonster.ActCount < 1)
        {
            DuelManager.Display1("该怪兽这回合已经行动过了".Trans(), Color.black, Vector2.zero);
        }
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        string desKey = string.Format("词条*{0}*描述", GameManager.skillDic[Skill.Attack].name);
        DuelManager.SetInfoText(desKey.Trans());
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        
    }
}
