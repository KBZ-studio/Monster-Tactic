using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveBtn : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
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
        DuelManager.skill = Skill.Move;
        GameManager.skillDic[Skill.Move].Init();
        GameManager.SetMvCursor();
    }
    private void OnEnable()
    {
        if (DuelManager.selectMonster == null)
            return;
        foreach (var bmSt in DuelManager.selectMonster.bmSts)
        {
            if (GameManager.stateDic[bmSt.State].offMove)
            {
                btn.interactable = false;
                return;
            }
        }
        if (DuelManager.selectMonster.MoveCount<1||DuelManager.moveCount<1)
        {
            btn.interactable = false;
        }
        else
        { btn.interactable = true; }
        //判断是否还剩行动机会，如果不剩则取消按钮交互，如果剩则激活
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (DuelManager.selectMonster.MoveCount < 1)
        {
            DuelManager.Display1("该怪兽已无法再进行移动".Trans(), Color.black, Vector2.zero);
        }
        else if (DuelManager.moveCount < 1)
        {
            DuelManager.Display1("该回合已无法再进行移动".Trans(), Color.black, Vector2.zero);
        }
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        string desKey = string.Format("词条*{0}*描述", GameManager.skillDic[Skill.Move].name);
        DuelManager.SetInfoText(desKey.Trans());
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {

    }
}
