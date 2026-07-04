using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WebLinkBtn : MonoBehaviour
{
    public string url = "";
    private Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OpenWebPage);
    }
    public void OpenWebPage()
    {
        Application.OpenURL(url);
    }
    public static void OpenURL(string customUrl)
    {
        Application.OpenURL(customUrl);
    }
}
