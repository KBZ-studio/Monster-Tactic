using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AskPan : MonoBehaviour
{
    private Button yesBtn;
    private Button noBtn;
    private Text askText;
    private BtnExt yesExt;
    private BtnExt noExt;

    private void Awake()
    {
        yesBtn = transform.Find("Yes").GetComponent<Button>();
        noBtn = transform.Find("No").GetComponent<Button>();
        askText = transform.Find("Text").GetComponent<Text>();
        yesExt = transform.Find("Yes").GetComponent<BtnExt>();
        noExt = transform.Find("No").GetComponent<BtnExt>();
    }

    public void SetPan(string txt,UnityAction yesCall,UnityAction noCall)
    {
        gameObject.transform.position = Camera.main.WorldToScreenPoint(Vector2.zero);
        SetText(txt);
        SetYesClick(yesCall);
        SetNoClick(noCall);
    }
    public void SetText(string txt)
    {
        askText.text = txt;
    }
    public void SetYesClick(UnityAction call)
    {
        yesBtn.onClick.RemoveAllListeners();
        yesExt.AddListener();
        yesBtn.onClick.AddListener(call);
    }
    public void SetNoClick(UnityAction call)
    {
        noBtn.onClick.RemoveAllListeners();
        noExt.AddListener();
        noBtn.onClick.AddListener(call);
    }
}
