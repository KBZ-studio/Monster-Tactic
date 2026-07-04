using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillWiki : PageText
{
    public override string LoadContent()
    {
        string cont="";
        foreach (var sk in GameManager.skillDic.Values)
        {
            if (!sk.install)
                continue;
            if (sk.name == "攻击" || sk.name == "移动")
                continue;
            string onceStr = "";
            if(sk.once)
            { onceStr = "限定技".Trans()+"."; }
            string desKey = string.Format("词条*{0}*描述", sk.name);
            cont += string.Format("*{0}:{1}{2} {3}{4}\r\n", sk.name.Trans(), desKey.Trans(), onceStr, "消耗".Trans(), sk.cost);
        }
        cont = cont.Trim();
        return cont;
    }
}
