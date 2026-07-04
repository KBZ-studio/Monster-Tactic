using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DuelOptBtn : MonoBehaviour
{
    private Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnBtn);
    }
    void OnBtn()
    {
        DuelManager.instance.menuPan.SetActive(!DuelManager.instance.menuPan.activeInHierarchy);
    }
}
