using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateSpr : MonoBehaviour//挂在怪兽状态图上
{
    public BMState bmState;

    private void OnMouseEnter()//显示状态说明
    {
        if (bmState == null)
            return;
        if (bmState.State == State.Null)
            return;
        string desKey = string.Format("词条*{0}*描述", GameManager.stateDic[bmState.State].name);
        string s = GameManager.stateDic[bmState.State].name.Trans() + ":" + desKey.Trans();
        DuelManager.SetInfoText(s);
    }
    private void OnMouseExit()
    {
        
    }
}
