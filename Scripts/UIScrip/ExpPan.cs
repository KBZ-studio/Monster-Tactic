using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExpPan : MonoBehaviour//通知栏
{
    private Text text;//通知文本
    private Button btn;//确认

    private void Awake()
    {
        text = GetComponentInChildren<Text>();
        btn = GetComponentInChildren<Button>();
        btn.onClick.AddListener(OnBtnClick);
    }
    private void OnBtnClick()
    {
        gameObject.SetActive(false);
    }
    public void Warn(string str)
    {
        if(!gameObject.activeInHierarchy)
        {
            gameObject.SetActive(true);
            gameObject.transform.position = Camera.main.WorldToScreenPoint(Vector2.zero);
            text.text = str;
        }
        else if (this == GameManager.expPanel1 && !GameManager.expPanel2.gameObject.activeInHierarchy)//pan1已经被占用但pan2闲置
        {
            GameManager.expPanel2.Warn(str);
        }
    }
}
