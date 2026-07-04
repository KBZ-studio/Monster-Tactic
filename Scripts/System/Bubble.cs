using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Bubble : MonoBehaviour,IPointerClickHandler
{
    public Text text;
    private RectTransform rect;
    public int index;//左边为1右边为2
    private static float defXL = -20f;//左边隐藏时的x坐标
    private static float defXR = 20;//右边隐藏时的x坐标
    private static float enterXL=-5;//伸出时的x坐标
    private static float enterXR=5f;
    private static float y=3;//y坐标

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        text = GetComponentInChildren<Text>();
    }
    private void Start()
    {
        index = name == "BubbleL" ? 1 : 2;//判断在左还是右
        if(index==1)
        { rect.position = Camera.main.WorldToScreenPoint(new Vector2(defXL, y)); }
        else
        { rect.position = Camera.main.WorldToScreenPoint(new Vector2(defXR, y)); }
    }
    public void Show()
    {
        Enter();
        StartCoroutine("ShowTimer");
    }
    public void Enter()
    {
        if (index == 1)
        { transform.DOMove(Camera.main.WorldToScreenPoint(new Vector2(enterXL, y)), 1).SetEase(Ease.Linear); }
        else
        { transform.DOMove(Camera.main.WorldToScreenPoint(new Vector2(enterXR, y)), 1).SetEase(Ease.Linear); }
    }
    public void Exit()
    {
        if (index == 1)
        { transform.DOMove(Camera.main.WorldToScreenPoint(new Vector2(defXL, y)), 1).SetEase(Ease.Linear); }
        else
        { transform.DOMove(Camera.main.WorldToScreenPoint(new Vector2(defXR, y)), 1).SetEase(Ease.Linear); }
    }
    public IEnumerator ShowTimer()
    {
        yield return new WaitForSeconds(4);
        Exit();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        Exit();
    }
}
