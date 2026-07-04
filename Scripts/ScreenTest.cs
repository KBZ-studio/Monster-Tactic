using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenTest : MonoBehaviour
{
    float factWidth;//设备屏幕实际宽
    float factHeight;//设备屏幕实际高
    void Start()
    {
        //获取设备屏幕实际宽
        factWidth = Screen.width;
        //获取设备屏幕实际高
        factHeight = Screen.height;
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.F))
        {
            Screen.fullScreen = true;
            Debug.Log("全屏");
        }
        if (Input.GetKey(KeyCode.Space))
        {
            Screen.fullScreen = false;
            Debug.Log("退出全屏");
        }
    }
}
