using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatSelect : MonoBehaviour
{
    public GameObject barPref;
    public static string curContent;//curText内容的中文版
    public static Text curText;
    private static Transform chatsParent;
    private static Button sendBtn;
    private static Button closeBtn;

    private void Awake()
    {
        //获取UI并绑定方法
        curText = transform.Find("CurChat/Text").GetComponent<Text>();
        chatsParent = transform.Find("ChatList/Chats");
        sendBtn= transform.Find("Send").GetComponent<Button>();
        closeBtn = transform.Find("Close").GetComponent<Button>();
        sendBtn.onClick.AddListener(OnSend);
        closeBtn.onClick.AddListener(OnClose);
        //创建bar并设置父物体、文本、绑定方法
        int order = 1;
        while (GameManager.dChatDic.ContainsKey(order))
        {
            ChatBar cb = Instantiate(barPref, chatsParent).GetComponent<ChatBar>();
            cb.Set(order);
            if(order==1)
            {
                cb.OnClick();
            }
            order++;
        }
    }
    private void OnSend()
    {
        bool succ = DuelManager.SendChatClick(curContent);
        if (succ)
        { gameObject.SetActive(false); }
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
}
