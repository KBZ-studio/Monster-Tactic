using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EntryTMP : MonoBehaviour, IPointerClickHandler
{
    private TMP_Text tmp;
    private static Color colEntry = Color.blue;//词条颜色

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(tmp, eventData.position, eventData.pressEventCamera);//尝试获取词语链接
        if (linkIndex != -1)//如果是带链接的词语
        {
            TMP_LinkInfo linkInfo = tmp.textInfo.linkInfo[linkIndex];
            string word = linkInfo.GetLinkID();//找到该链接所对应的词语
            string entryDesc = FindEntryDesc(word);
            if(!string.IsNullOrEmpty(entryDesc))
            { tmp.SetTmpText(entryDesc);  }
        }
    }
    public static string FindEntryDesc(string word)
    {
        string desc="";
        string descKey = "";
        string entry = Tool.FindKey(LangManager.langDic[LangManager.Lang], word);
        if (!string.IsNullOrEmpty(entry))//trans里有词条
        { descKey = string.Format("词条*{0}*描述", entry); }
        if (LangManager.langDic[LangManager.Lang].ContainsKey(descKey))//如果该词条的描述能直接在trans里找到
        { desc = LangManager.langDic[LangManager.Lang][descKey]; }
        else if (GameManager.monDataDic.ContainsKey(entry))//去怪兽字典里寻找
        {
            MonsterData md = GameManager.monDataDic[entry];
            string skillStr = "";
            if (md.skills.Count > 0)
            {
                skillStr = "\r\n" + "技能".Trans() + ":";
                for (int i = 0; i < md.skills.Count; i++)
                {
                    skillStr += GameManager.skillDic[md.skills[i]].name.Trans();
                    if (i >= md.skills.Count - 1)
                    { skillStr += "."; }
                    else
                    { skillStr += "、"; }
                }
            }
            string autoStr = "";
            if (md.bornSkill != AutoEffect.Null)
            { autoStr += "\r\n" + "战吼".Trans() + ":" + GameManager.autoEffDic[md.bornSkill].descrip.Trans() + "."; }
            if (md.deSkill != AutoEffect.Null)
            { autoStr += "\r\n" + "亡语".Trans() + ":" + GameManager.autoEffDic[md.deSkill].descrip.Trans() + "."; }
            string costStr = "";
            desc = string.Format("怪兽信息模板A".Trans(), md.name.Trans(), md.level, md.health, md.atk, md.focus, md.speed, skillStr, autoStr, costStr);
        }
        else//去道具字典里寻找
        {
            ItemBase ib = GameManager.itemDic.FirstOrDefault(kvp => kvp.Value.name == entry).Value;
            if(ib!=null)
            {
                desc = ib.Intro();
            }
        }
        return desc;
    }
    public static string ProcessText(string content)//使用正则表达式来对TMP里的标志词添加链接和颜色
    {
        Regex regex = new Regex(@"\[(.*?)\]");

        string newText = regex.Replace(content,
            match => $"<color=#{ColorUtility.ToHtmlStringRGBA(colEntry)}><b><u><link=\"{match.Groups[1].Value}\"><u>{match.Groups[1].Value}</u></link></u></b></color>");

        return newText;
    }
}
