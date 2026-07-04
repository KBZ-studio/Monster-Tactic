using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AsCell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler//选择外援时的外援图片按钮
{
    public Button btn;
    public Image ima;
    public string asName;
    public int index;

    private void Awake()
    {
        btn = GetComponentInChildren<Button>();
        ima = GetComponentInChildren<Image>();
        btn.onClick.AddListener(OnClick);
    }
    void OnClick()
    {
        if (AsSelect.group == Group.NoGroup)
            return;
        //刷新相关数据并保存
        AsSelect.groupData.asMon = GameManager.monDataDic[asName];
        AsSelect.asIndex = index;
        if (My.ident == Identity.Null)
        { PlayerPrefs.SetInt(AsSelect.groupData.name, index); }
        My.MyAsName = AsSelect.groupData.asMon.name;
        //同步图片
        AsSelect.asImage.sprite = GameManager.monDataDic[asName].sprite;
        SelectManager.asList.gameObject.SetActive(false);
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        if (asName == null || asName == "")
            return;
        MonsterData monsterData = GameManager.monDataDic[asName];
        string skillStr = "";
        if (monsterData.skills.Count > 0)
        {
            skillStr = "技能".Trans() + ":";
            for (int i = 0; i < monsterData.skills.Count; i++)
            {
                skillStr += GameManager.skillDic[monsterData.skills[i]].name.Trans();
                if (i >= monsterData.skills.Count - 1)
                { skillStr += "."; }
                else
                { skillStr += "、"; }
            }
        }
        string autoStr = "";
        if (monsterData.bornSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "战吼".Trans() + ":" + GameManager.autoEffDic[monsterData.bornSkill].descrip.Trans(); }
        if (monsterData.deSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "亡语".Trans() + ":" + GameManager.autoEffDic[monsterData.deSkill].descrip.Trans(); }
        SelectManager.infoText.text = string.Format("怪兽信息模板D".Trans(), monsterData.name.Trans(), monsterData.health, monsterData.atk,monsterData.focus, monsterData.speed, skillStr, autoStr);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        SelectManager.infoText.text = null;
    }
}
