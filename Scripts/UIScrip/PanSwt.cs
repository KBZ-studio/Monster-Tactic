using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanSwt : MonoBehaviour//面板切换按钮
{
    public int index;
    public Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClick);
    }
    public void OnClick()
    {
        foreach (var swt in RecordPan.instance.switches)
        {
            if(swt!=this)
            { swt.btn.interactable = true; }
            else
            { btn.interactable = false; }
        }
        for (int i = 0; i < RecordPan.instance.pans.Count; i++)
        {
            if (i == index)
            { RecordPan.instance.pans[i].SetActive(true); }
            else
            { RecordPan.instance.pans[i].SetActive(false); }
        }
    }
}
