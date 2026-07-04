using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PassInput : MonoBehaviour
{
    public InputField inputField;//密码栏
    public Button confirmBtn;//确认按钮

    private void Awake()
    {
        inputField = GetComponentInChildren<InputField>();
        confirmBtn = GetComponentInChildren<Button>();
    }
}
