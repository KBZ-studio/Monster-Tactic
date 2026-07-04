using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DuelMenu : MonoBehaviour
{
    public GameObject configPan;
    public GameObject chatSelPan;
    private static Button configBtn;
    private static Button chatBtn;
    private static Button helpBtn;
    private static Button closeBtn;

    private void Awake()
    {
        configBtn = transform.Find("BtnList/ConfigBtn").GetComponent<Button>();
        chatBtn = transform.Find("BtnList/ChatBtn").GetComponent<Button>();
        helpBtn = transform.Find("BtnList/HelpBtn").GetComponent<Button>();
        closeBtn = transform.Find("BtnList/CloseBtn").GetComponent<Button>();
        configBtn.onClick.AddListener(OnConfig);
        chatBtn.onClick.AddListener(OnChat);
        helpBtn.onClick.AddListener(OnHelp);
        closeBtn.onClick.AddListener(OnClose);
    }
    private void OnEnable()
    {
        if(My.ident!=Identity.Duelist)
        { chatBtn.gameObject.SetActive(false); }
        else
        { chatBtn.gameObject.SetActive(true); }
    }
    private void OnConfig()
    {
        configPan.SetActive(true);
        gameObject.SetActive(false);
    }
    private void OnChat()
    {
        chatSelPan.SetActive(true);
        gameObject.SetActive(false);
    }
    private void OnHelp()
    {
        GameManager.instance.helpPan.SetActive(true);
        gameObject.SetActive(false);
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
}
