using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenDuInfo : MonoBehaviour
{
    private void Awake()
    {
        if (My.ident != Identity.Duelist && My.ident != Identity.RePlay)
        {
            gameObject.SetActive(false);
            return;
        }
        GetComponent<Button>().onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        DuelManager.instance.pyInfoPan.SetActive(!DuelManager.instance.pyInfoPan.activeInHierarchy);
    }
}
