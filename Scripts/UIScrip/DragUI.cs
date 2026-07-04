using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// 直接添加到需要拖拽的UI上使用。或者添加到其子物体并对controlRtf赋值。
/// </summary>
public class DragUI : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    [Header("Setting")]
    public bool clampToScreen = true;  // 限制在屏幕内
    public RectTransform controlRtf;//所拖拽的物体的rtf
    public RectTransform canvasRect;// Canvas的RectTransform

    private Vector2 originalPosition;

    void Start()
    {
        if (controlRtf == null)
        { controlRtf = GetComponent<RectTransform>(); }

        // 如果没有指定Canvas，自动查找父级Canvas
        if (canvasRect == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
                canvasRect = canvas.GetComponent<RectTransform>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPosition = controlRtf.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 获取拖动距离
        Vector2 delta = eventData.delta;

        // 移动UI
        Vector2 newPosition = controlRtf.anchoredPosition + delta;

        if (clampToScreen)
        {
            newPosition = ClampToScreen(newPosition);
        }

        controlRtf.anchoredPosition = newPosition;
    }

    Vector2 ClampToScreen(Vector2 position)
    {
        if (canvasRect == null) return position;

        // 获取UI自身的大小
        Vector2 uiSize = controlRtf.sizeDelta;

        // 获取Canvas的大小
        Vector2 canvasSize = canvasRect.sizeDelta;

        // 获取锚点偏移量
        Vector2 anchorOffset = new Vector2(
            canvasSize.x * (controlRtf.anchorMin.x + controlRtf.anchorMax.x) / 2f,
            canvasSize.y * (controlRtf.anchorMin.y + controlRtf.anchorMax.y) / 2f
        );

        // 计算边界
        float minX = -canvasSize.x + uiSize.x / 2f;
        float maxX = canvasSize.x - uiSize.x / 2f;
        float minY = -canvasSize.y + uiSize.y / 2f;
        float maxY = canvasSize.y - uiSize.y / 2f;

        // 根据锚点调整边界
        minX += anchorOffset.x;
        maxX -= anchorOffset.x;
        minY += anchorOffset.y;
        maxY -= anchorOffset.y;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        return position;
    }
}
