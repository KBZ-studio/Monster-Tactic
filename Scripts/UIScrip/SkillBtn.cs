using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillBtn : MonoBehaviour, IPointerClickHandler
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
        DuelManager.instance.skillPanel.SetActive(true);
        SkillCell[] cells = DuelManager.instance.skillPanel.GetComponentsInChildren<SkillCell>();
        for (int i = 0; i < cells.Length; i++)//清空原先的技能面板
        {
            DuelManager.skillCellPool.Recyc(cells[i].gameObject);
        }
        BattleMonster seleMon = DuelManager.selectMonster;
        if(seleMon.GetSkills().Count==0)//若技能为空
        {
            GameObject obj = DuelManager.skillCellPool.Get();
            obj.GetComponent<SkillCell>().Skill = Skill.Null;
        }
        else//根据所选怪兽信息加载技能面板
        {
            for (int i = 0; i < seleMon.GetSkills().Count; i++)
            {
                GameObject obj = DuelManager.skillCellPool.Get();
                Skill skill = seleMon.GetSkills()[i];
                obj.GetComponent<SkillCell>().Skill = skill;
            }
        }
    }
    private void OnEnable()
    {
        if (DuelManager.selectMonster == null)
            return;
        foreach (var bmSt in DuelManager.selectMonster.bmSts)
        {
            if (GameManager.stateDic[bmSt.State].offSkill)
            {
                btn.interactable = false;
                return;
            }
        }
        if (DuelManager.selectMonster.ActCount < 1)
        {
            btn.interactable = false;
        }
        else
        { btn.interactable = true; }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (DuelManager.selectMonster.ActCount < 1)
        {
            DuelManager.Display1("该怪兽这回合已经行动过了".Trans(), Color.black,Vector2.zero);
        }
    }
}
