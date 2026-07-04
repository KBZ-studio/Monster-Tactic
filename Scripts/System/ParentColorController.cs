using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

public class ParentColorController : MonoBehaviour
{
    private List<SpriteRenderer> spriteRenderers = new List<SpriteRenderer>();
    private List<TextMesh> textMeshes = new List<TextMesh>();
    private List<Text> uiTexts = new List<Text>();
    private List<Image> images = new List<Image>();

    void Awake()
    {
        GetAllChildComponents();
    }
    public void GetAllChildComponents()
    {
        // 获取所有子物体中的SpriteRenderer组件
        spriteRenderers.Clear();
        spriteRenderers.AddRange(GetComponentsInChildren<SpriteRenderer>());

        // 获取所有子物体中的TextMesh组件
        textMeshes.Clear();
        textMeshes.AddRange(GetComponentsInChildren<TextMesh>());

        // 获取所有子物体中的UI Text组件
        uiTexts.Clear();
        uiTexts.AddRange(GetComponentsInChildren<UnityEngine.UI.Text>());

        // 获取所有子物体中的Image组件
        images.Clear();
        images.AddRange(GetComponentsInChildren<Image>());
    }
    public Tween DoAllAlpha(float alpha, float durat)//同时给所有子物体的透明度施加动画
    {
        Tween parallelTween = null;
        Sequence seq = DOTween.Sequence();
        foreach (var sr in spriteRenderers)
        {
            if (sr != null)
            {
                Color col = sr.color;
                col.a = alpha;
                Tween tween = sr.DOColor(col, durat);
                parallelTween = seq.Join(tween);
            }
        }
        foreach (var tm in textMeshes)
        {
            if (tm != null)
            {
                Color col = tm.color;
                col.a = alpha;
                Tween tween = DoTMColor(tm, col, durat);
                parallelTween = seq.Join(tween);
            }
        }
        foreach (var uiText in uiTexts)
        {
            if (uiText != null)
            {
                Color col = uiText.color;
                col.a = alpha;
                Tween tween = uiText.DOColor(col, durat);
                parallelTween = seq.Join(tween);
            }
        }
        foreach (var img in images)
        {
            if (img != null)
            {
                Color col = img.color;
                col.a = alpha;
                Tween tween = img.DOColor(col, durat);
                parallelTween = seq.Join(tween);
            }
        }
        return parallelTween;
    }
    public static void DoAllAlpha(GameObject obj,float alpha, float durat)
    {
        ParentColorController pcc = GetObjectPCC(obj);
        pcc.DoAllAlpha(alpha, durat);
    }
    public void SetAllAlpha(float alpha)//同时设置所有子物体的透明度
    {
        foreach (var sr in spriteRenderers)
        {
            if (sr != null)
            {
                Color col = sr.color;
                col.a = alpha;
                sr.color = col;
            }
        }
        foreach (var tm in textMeshes)
        {
            if (tm != null)
            {
                Color col = tm.color;
                col.a = alpha;
                tm.color = col;
            }
        }
        foreach (var uiText in uiTexts)
        {
            if (uiText != null)
            {
                Color col = uiText.color;
                col.a = alpha;
                uiText.color = col;
            }
        }
        foreach (var img in images)
        {
            if (img != null)
            {
                Color col = img.color;
                col.a = alpha;
                img.color = col;
            }
        }
    }
    public static void SetAllAlpha(GameObject obj,float alpha)
    {
        ParentColorController pcc = GetObjectPCC(obj);
        pcc.SetAllAlpha(alpha);
    }

    public static ParentColorController GetObjectPCC(GameObject obj)
    {
        ParentColorController pcc;
        pcc = obj.GetComponent<ParentColorController>();
        if (pcc == null)
        { pcc = obj.AddComponent<ParentColorController>(); }
        return pcc;
    }
    private static Tweener DoTMColor(TextMesh textMesh, Color endValue, float duration)//TextMesh不能直接用DOColor方法,所以写这个方法替代
    {
        return DOTween.To(() => textMesh.color, x => textMesh.color = x, endValue, duration);
    }
}
