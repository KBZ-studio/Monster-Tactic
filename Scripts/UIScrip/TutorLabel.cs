using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorLabel : MonoBehaviour
{
    public static TutorLabel selectLabel;//被点击的label
    public Tutorial tutorial;
    public Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        selectLabel = this;
        TutorPan.instance.tutorBook.gameObject.SetActive(true);
        TutorPan.instance.gameObject.SetActive(false);
    }
}
