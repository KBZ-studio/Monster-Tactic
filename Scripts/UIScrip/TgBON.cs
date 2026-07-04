using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TgBON : MonoBehaviour
{
    private Toggle tg;

    private void Awake()
    {
        tg = GetComponent<Toggle>();
        tg.onValueChanged.AddListener(OnValChange);
        int num = PlayerPrefs.GetInt("bloOthNa",0); //代表开关状态
        if (num==0)
        { tg.isOn = false; }
        else
        { tg.isOn = true; }
    }
    private void OnValChange(bool isOn)
    {
        int num = 0;
        if (isOn)
        {
            GameConfig.bloOthNa = true; 
            num = 1; 
        }
        else
        { GameConfig.bloOthNa = false; }
        PlayerPrefs.SetInt("bloOthNa", num);
    }
}
