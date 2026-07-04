using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WaitPan : MonoBehaviour
{
    public Text txt;
    public Text btnTxt;
    public Button btn;
    public delegate void Dele1();

    private void Awake()
    {
        txt = GetComponentInChildren<Text>();
        btn = GetComponentInChildren<Button>();
        btnTxt=btn.GetComponentInChildren<Text>();
        btn.onClick.AddListener(Quit);
    }
    public void Quit()
    {
        gameObject.SetActive(false);
    }
    public void AddLtn(UnityAction call)
    {
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(Quit);
        btn.onClick.AddListener(call);
    }
}
