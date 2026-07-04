using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillCell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button btn;
    private Image skillIma;
    private Image disposIma;//限定技标记
    private Text costText;
    private Skill skill = Skill.Null;
    public Skill Skill
    {
        get { return skill; }
        set
        {
            skill = value;
            disposIma.gameObject.SetActive(false);
            if (Skill == Skill.Null)
            {
                skillIma.sprite = GameManager.instance.emptySprite;
                costText.text = "";
                btn.interactable = false;
                return; 
            }
            skillIma.sprite = GameManager.skillSprDic[skill];
            costText.text = GameManager.skillDic[skill].cost.ToString();
            if (GameManager.skillDic[skill].CanUse())//满足使用条件
            {
                btn.interactable = true;
                btn.onClick.AddListener(OnClick);
            }
            else//不满足使用条件
            {
                btn.interactable = false;
            }
            if(GameManager.skillDic[skill].once)//如果是限定技则激活标记
            { disposIma.gameObject.SetActive(true); }
        }
    }

    void Awake()
    {
        btn = GetComponentInChildren<Button>();
        skillIma=btn.GetComponent<Image>();
        disposIma= transform.Find("DisposIma").GetComponentInChildren<Image>();
        costText = transform.Find("EnerCost/Cost").GetComponentInChildren<Text>();
    }
    private void OnClick()
    {
        if (Skill == Skill.Null)
            return;
        DuelManager.instance.skillPanel.SetActive(false);
        DuelManager.skill = skill;
        GameManager.skillDic[skill].Init();
        GameManager.SetSkCursor();
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        if (Skill == Skill.Null)
            return;
        string onceStr = "";
        if (GameManager.skillDic[skill].once)
        { onceStr = "限定技".Trans() + ","; }
        string desKey = string.Format("词条*{0}*描述", GameManager.skillDic[skill].name);
        string s = string.Format("{0}:{1}{2}", GameManager.skillDic[skill].name.Trans(), onceStr, desKey.Trans());
        DuelManager.SetInfoText(s);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        
    }
}
