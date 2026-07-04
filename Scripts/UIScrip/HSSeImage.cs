using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HSSeImage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)//显示说明
    {
        string desKey = string.Format("词条*{0}*描述", GameManager.homeSkiDic[My.MyHomeSki].name);
        SelectManager.infoText.text = string.Format("{0}:{1}", GameManager.homeSkiDic[My.MyHomeSki].name.Trans(), desKey.Trans());
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        SelectManager.infoText.text = null;
    }
}
