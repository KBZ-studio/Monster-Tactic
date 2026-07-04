using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenTutPan : MonoBehaviour
{
    public GameObject tutPan;
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        tutPan.SetActive(true);
    }
}
