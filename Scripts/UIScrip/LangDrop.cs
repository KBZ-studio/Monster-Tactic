using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LangDrop : MonoBehaviour
{
    private Dropdown dropdown;
    void Awake()
    {
        dropdown = GetComponent<Dropdown>();
        dropdown.onValueChanged.AddListener(DropValueChanged);
        for (int i = 0; i < dropdown.options.Count; i++)
        {
            if (dropdown.options[i].text == LangManager.Lang.ToString())
            {
                dropdown.value = i;
                break;
            }
        }
    }
    void DropValueChanged(int value)
    {
        LangManager.Lang = (Language)Enum.Parse(typeof(Language), dropdown.options[value].text);
    }
}
