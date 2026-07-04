using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipMark : MonoBehaviour//短暂提示
{
    public Image ima;
    public Text text;
    public RectTransform rt;

    private void Awake()
    {
        ima = GetComponent<Image>();
        text = GetComponentInChildren<Text>();
        rt = GetComponent<RectTransform>();
    }
}
