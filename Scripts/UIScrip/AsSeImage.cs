using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AsSeImage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (AsSelect.group == Group.NoGroup)
            return;
        //if (My.myReady)
        //    return;
        SelectManager.asList.gameObject.SetActive(true);
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)//显示说明
    {
        if(AsSelect.instance.Group== Group.NoGroup)
            return;
        MonsterData monsterData= AsSelect.groupData.asMon;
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
        { autoStr += "\r\n" + "战吼".Trans()+ ":" + GameManager.autoEffDic[monsterData.bornSkill].descrip.Trans(); }
        if (monsterData.deSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "亡语".Trans() + ":" + GameManager.autoEffDic[monsterData.deSkill].descrip.Trans(); }
        SelectManager.infoText.text = string.Format("怪兽信息模板D".Trans(), monsterData.name.Trans(), monsterData.health, monsterData.atk, monsterData.focus, monsterData.speed, skillStr, autoStr);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        SelectManager.infoText.text = null;
    }
}
