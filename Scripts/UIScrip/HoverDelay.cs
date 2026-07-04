using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverDelay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool isHovering = false;
    public float delay = 1;
    public Coroutine dhCorout;

    public virtual void OnMouseEnter()
    {
        dhCorout = StartCoroutine(DelayHover());
    }
    public virtual void OnMouseExit()
    {
        isHovering = false;
        StopCoroutine(dhCorout);
        ExitDo();
    }
    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        dhCorout=StartCoroutine(DelayHover());
    }
    public virtual void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        StopCoroutine(dhCorout);
        ExitDo();
    }
    IEnumerator DelayHover()
    {
        isHovering = true;
        yield return new WaitForSeconds(delay); // 等待延迟时间
        if (isHovering)
        {
            DelayDo();
        }
    }
    public virtual void DelayDo()
    { }
    public virtual void ExitDo()
    { }
}
