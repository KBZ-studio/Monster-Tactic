using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatBar : MonoBehaviour
{
    private Text barTxt;
    private Button btn;
    private int txtOrder;

    private void Awake()
    {
        barTxt = GetComponentInChildren<Text>();
        btn = GetComponentInChildren<Button>();
        btn.onClick.AddListener(OnClick);
    }
    public void Set(int order)
    {
        txtOrder = order;
        barTxt.text= GameManager.dChatDic[order].text.Trans();
    }
    public void OnClick()
    {
        ChatSelect.curText.text = barTxt.text;
        ChatSelect.curContent = GameManager.dChatDic[txtOrder].text;
    }
}
