using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorPan : MonoBehaviour
{
    public static TutorPan instance;
    public static Button closeBtn;
    public GameObject labelPref;
    public TutorBook tutorBook;

    private void Awake()
    {
        instance = this;
        closeBtn = transform.Find("Close").GetComponent<Button>();
        closeBtn.onClick.AddListener(OnClose);
        Transform parent = transform.Find("ListPan");
        foreach (var key in GameManager.tutorDic.Keys)
        {
            TutorLabel label = Instantiate(labelPref, parent).GetComponent<TutorLabel>();
            label.tutorial = key;
            string titleKey = $"教学名&{label.tutorial}";
            Text labelText = label.GetComponentInChildren<Text>();
            labelText.text = titleKey.Trans();
        }
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
}
