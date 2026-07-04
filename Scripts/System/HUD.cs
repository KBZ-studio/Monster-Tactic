using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HUD : MonoBehaviour
{
    public float speed = 1.5f;
    public float time = 1f;
    public int fontSize = 50;
    public Color color;
    public string text;
    public bool randomDir;
    private MeshRenderer meshRen;
    private TextMesh textMesh;
    private void Awake()
    {
        meshRen = GetComponent<MeshRenderer>();
        textMesh = GetComponent<TextMesh>();
    }
    public void Scroll2()//逐渐变透明的滚动
    {
        textMesh.fontSize = fontSize;
        textMesh.color = color;
        textMesh.text = text;
        meshRen.material.color = new Color(1, 1, 1, 1);//重置透明度
        transform.localScale = new Vector2(1f, 1f);//重置大小
        Vector2 target = new Vector2(0, speed * time);
        if(randomDir)
        {
            float x = Random.Range(-1.5f, 1.5f);
            float y = Mathf.Sqrt(Mathf.Pow(speed * time, 2) - Mathf.Pow(x, 2));
            target = new Vector2(x, y); 
        }
        transform.DOBlendableMoveBy(target, time).SetEase(Ease.Linear);
        meshRen.material.DOFade(0, time);
    }
    public void Scroll3()//由小变大的滚动
    {
        textMesh.fontSize = fontSize;
        textMesh.color = color;
        textMesh.text = text;
        meshRen.material.color = new Color(1, 1, 1, 1);//重置透明度
        float moveTime;//字体移动的时间
        if(time<2)
        {
            moveTime = time-0.5f;
        }
        else
        {
            moveTime = time - 1.4f;
        }
        float ofs = Random.Range(-0.5f, 0.5f);
        Vector2 target = new Vector2(ofs, speed * moveTime);
        transform.localScale = new Vector2(0.1f, 0.1f);
        transform.DOBlendableMoveBy(target, moveTime).SetEase(Ease.Linear);
        transform.DOBlendableScaleBy(new Vector2(1,1),moveTime).SetEase(Ease.Linear);//缩放
    }
}
