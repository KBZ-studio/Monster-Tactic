using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TgBMN : MonoBehaviour
{
    private Toggle tg;

    private void Awake()
    {
        tg = GetComponent<Toggle>();
        tg.onValueChanged.AddListener(OnValChange);
        int num = PlayerPrefs.GetInt("bloMyNa",0); //代表开关状态
        if (num == 0)
        { tg.isOn = false; }
        else
        { tg.isOn = true; }
    }
    private void OnValChange(bool isOn)
    {
        int num = 0;
        if (isOn)
        { 
            GameConfig.bloMyNa = true;
            num = 1;
        }
        else
        { GameConfig.bloMyNa = false; }
        PlayerPrefs.SetInt("bloMyNa", num);
    }
}
