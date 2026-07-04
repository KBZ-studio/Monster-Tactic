using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpCursor : MonoBehaviour
{
    public static SpCursor instance;
    public Image ima;

    private void Awake()
    {
        instance = this;
        ima = GetComponent<Image>();
    }
    private void Update()
    {
        ima.rectTransform.position = Input.mousePosition;
    }
}
