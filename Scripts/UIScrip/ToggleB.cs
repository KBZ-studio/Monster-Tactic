using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleB : MonoBehaviour//切换式Toggle
{
    private GameObject offIma;//关闭时显示的图片
    private GameObject onIma;//打开时显示的图片
    private Button btn;
    public Action<bool> act;//开关时需要调用的回调函数
    public Func<bool, bool> check;//用于判断是否满足点击条件
    private bool isOn;

    void Awake()
    {
        btn = transform.GetComponent<Button>();
        offIma = GameObject.Find("OffIma");
        onIma= GameObject.Find("OnIma");
        btn.onClick.AddListener(GetDown);
        onIma.SetActive(false);
        offIma.SetActive(true);
        isOn = false;
    }
    void GetDown()
    {
        if(check?.Invoke(isOn)==false)//如果不满足点击条件
        { return; }
        isOn = !isOn;
        if (isOn)
        {
            onIma.SetActive(true);
            offIma.SetActive(false);
        }
        else
        {
            onIma.SetActive(false);
            offIma.SetActive(true);
        }
        act?.Invoke(isOn);
    }
}
