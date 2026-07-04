using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 其实可以不用，直接在场景里把Pan2禁用就行
/// </summary>
public class OptPan : MonoBehaviour
{
    private GameObject pan1;
    private GameObject pan2;
    private void Awake()
    {
        pan1 = GameObject.Find("Pan1");
        pan2 = GameObject.Find("Pan2");
    }
    private void OnEnable()//每次打开，只显示其中一个子窗口
    {
        pan1.SetActive(true);
        pan2.SetActive(false);
    }
}
