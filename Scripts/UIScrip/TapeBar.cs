using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.EventSystems;

public class TapeBar : MonoBehaviour, IPointerClickHandler
{
    [HideInInspector]
    public Text txt;

    private void Awake()
    {
        txt=transform.GetComponentInChildren<Text>();
    }
    public void OnPointerClick(PointerEventData eventData)//点击时将输入框里的文字替换
    {
        TapePan.instance.inField.text = txt.text;
    }
}
