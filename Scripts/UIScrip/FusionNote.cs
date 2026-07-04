using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionNote : PageText
{
    public override string Content
    {
        get
        {
            content = LoadContent();//由于合成笔记在游戏中可能发生变化，所以每次打开都需要重新Load
            return content;
        }
        set { content = value; }
    }
    public override string LoadContent()
    {
        string cont = "";
        foreach (var kv in GameManager.monCollDic)
        {
            MonsterData md = GameManager.monDataDic[kv.Key];
            if (md.materials.Count < 2)
                continue;
            string str = "?" + "=";
            if (kv.Value == true)
            {
                str = md.name.Trans() + "=";
                for (int i = 0; i < md.materials.Count; i++)
                {
                    string matName = md.materials[i];
                    str += matName.Trans();
                    if (i == 0)
                    { str += " + "; }
                }
            }
            else
            { str += "? + ?"; }
            cont += string.Format("*{0}\r\n", str);
        }
        cont = cont.Trim();
        return cont;
    }
    public override void OpenBook()//这里重写是因为每次打开内容都可能会变
    {
        page = 1;
        if (Strs.Count < page)//如果之前没有第1页
        {
            SetText(text, Content);
            Strs.Add(text.text);
            remainCon = Content.Substring(text.text.Length);
        }
        else//如果之前已经有第1页
        {
            SetText(text, Content);//因为内容会变所以要重新加载Content
        }
        lastBtn.interactable = false;
        nextBtn.interactable = true;
        if (Strs.Count < page + 1 && remainCon.Length <= 0)//如果这是最后一页则禁用nextBtn
        { nextBtn.interactable = false; }
    }
}
