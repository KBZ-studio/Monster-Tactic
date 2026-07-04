using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CollectCell : HoverDelay
{
    private MonsterData md;
    private Image ima;
    private GameObject shineObj;//特效

    private void Awake()
    {
        ima = transform.Find("MonIma").GetComponent<Image>();
        shineObj = transform.Find("MonIma/Shine").gameObject;
    }
    public void Set(string monName)
    {
        if(GameManager.monCollDic[monName]==false)//如果该mon没有解锁则将图片设为默认
        {
            ima.sprite = GallManager.instance.defSpr;
            md = null;
            shineObj.SetActive(false);
            return;
        }
        md = GameManager.monDataDic[monName];
        ima.sprite = md.sprite;
        shineObj.SetActive(true);
    }
    public override void DelayDo()
    {
        if (md == null)
            return;
        GallManager.instance.detImage.sprite= md.sprite;
        string skillStr = "";
        if (md.skills.Count>0)
        {
            skillStr = "\r\n" + "技能".Trans()+ ":";
            for (int i = 0; i < md.skills.Count; i++)
            {
                skillStr += string.Format("[{0}]", GameManager.skillDic[md.skills[i]].name.Trans());
                if (i >= md.skills.Count - 1)
                { skillStr += "."; }
                else
                { skillStr += "、"; }
            }
        }
        string autoStr = "";
        if (md.bornSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "战吼".Trans()+":" + GameManager.autoEffDic[md.bornSkill].descrip.Trans() + "."; }
        if (md.deSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "亡语".Trans()+":" + GameManager.autoEffDic[md.deSkill].descrip.Trans() + "."; }
        string costStr = "\r\n";
        if (md.level == 1)
        {
            costStr += string.Format("召唤消耗模板D".Trans(), DuelConfig.sumHPL1);
        }
        else if (md.level == 2)
        {
            costStr += string.Format("召唤消耗模板E".Trans(), md.sumEner);
        }
        else if (md.level == 3)
        {
            costStr += string.Format("召唤消耗模板F".Trans(), DuelConfig.unlockHP, md.sumEner);
        }
        if (md.group == Group.Fusion || md.group == Group.Free || md.group == Group.SP)
        {
            costStr = "";
        }
        string metalStr = "";
        if(md.materials.Count>0)
        {
            metalStr = "\r\n" + "融合素材".Trans()+":";
            for (int i = 0; i < md.materials.Count; i++)
            {
                metalStr += md.materials[i].Trans();
                if(i>= md.materials.Count-1)
                { metalStr += "."; }
                else
                { metalStr += "、"; }
            }
        }
        string desc = string.Format("怪兽信息模板C".Trans(), md.name.Trans(), md.level, md.health, md.atk, md.focus, md.speed, skillStr, autoStr, costStr, metalStr);
        GallManager.instance.detText.SetTmpText(desc);
    }
}
