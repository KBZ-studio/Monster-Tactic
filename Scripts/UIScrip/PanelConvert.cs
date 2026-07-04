using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelConvert : MonoBehaviour
{
    public Image toPanel;//需要弹出的窗口
    public Image exitPanel;//需要关闭的窗口

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }
    void OnClick()
    {
        if (toPanel == null)
            return;
        if (exitPanel == null)
        { transform.parent.gameObject.SetActive(false); }
        else
        { exitPanel.gameObject.SetActive(false); }
        toPanel.gameObject.SetActive(true);
    }
}
