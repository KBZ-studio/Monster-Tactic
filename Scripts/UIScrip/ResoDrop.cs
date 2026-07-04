using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResoDrop : MonoBehaviour
{
    private Dropdown dropdown;
    void Awake()
    {
        dropdown = GetComponent<Dropdown>();
        dropdown.onValueChanged.AddListener(DropValueChanged);
        dropdown.value = PlayerPrefs.GetInt("resolValue", 0);
        for (int i = 0; i < dropdown.options.Count; i++)
        {
            dropdown.options[i].text = dropdown.options[i].text.Trans();
        }
        switch (dropdown.value)
        {
            case 0: Screen.SetResolution(1600, 900, false); break;
            case 1: Screen.SetResolution(1600, 900, true); break;
            default: Screen.SetResolution(1600, 900, false); break; 
        }
    }
    void DropValueChanged(int value)
    {
        switch (value)
        {
            case 0: Screen.SetResolution(1600, 900, false); break;
            case 1: Screen.SetResolution(1600, 900, true); break;
            default: Screen.SetResolution(1600, 900, false); break;
        }
        PlayerPrefs.SetInt("resolValue", value);
    }
}
