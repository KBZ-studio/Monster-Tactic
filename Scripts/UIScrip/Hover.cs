using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hover : MonoBehaviour//悬浮提示框
{
    public float maxWidth = 170;//能收缩的最大宽度
    public float minWidth = 80;//能收缩的最小宽度
    public float maxHei = 150;//能收缩的最大高度
    public float minHei = 50;//能收缩的最小高度
    private Text text;//说明文本，需添加ContentSizeFitter组件
    private Image image;//需添加Mask组件

    private void Awake()
    {
        text = transform.GetComponentInChildren<Text>();
        image = transform.GetComponent<Image>();
        text.UnregisterDirtyVerticesCallback(OnChanged);
        text.RegisterDirtyVerticesCallback(OnChanged);
    }
    public void Display(string str, Transform tf)
    {
        gameObject.SetActive(true);
        text.text = str;
        OnChanged();
        float tfx;
        float tfy;
        if (tf.gameObject.layer == LayerMask.NameToLayer("UI"))
        {
            tfx = tf.position.x;
            tfy = tf.position.y;
        }
        else//在物体上显示需要转换坐标
        {
            tfx = Camera.main.WorldToScreenPoint(tf.position).x;
            tfy = Camera.main.WorldToScreenPoint(tf.position).y;
        }
        float x = tfx;
        float y = tfy;
        if (Mathf.Abs(tfx - Screen.width) < image.rectTransform.rect.width)//距离屏幕右侧太近
        {
            x -= image.rectTransform.rect.width / 2;
            x -= 5;
        }
        else//默认在右方
        {
            x += image.rectTransform.rect.width / 2;
            x += 5;
        }
        if (Mathf.Abs(tfy - Screen.height) < image.rectTransform.rect.height)//距离屏幕上侧太近
        {
            y -= image.rectTransform.rect.height / 2;
            y -= 5;
        }
        else//默认在上方
        {
            y += image.rectTransform.rect.height / 2;
            y += 5;
        }
        transform.position = new Vector2(x, y);
    }
    private void OnChanged()
    {
        float newWid;
        float newHei;
        if (text.rectTransform.rect.width < minWidth)
        { newWid = minWidth; }
        else if (text.rectTransform.rect.width > maxWidth)
        { newWid = maxWidth; }
        else
        { newWid = text.rectTransform.rect.width; }
        if (text.rectTransform.rect.height < minHei)
        { newHei = minHei; }
        else if (text.rectTransform.rect.height > maxHei)
        { newHei = maxHei; }
        else
        { newHei = text.rectTransform.rect.height; }
        image.rectTransform.sizeDelta = new Vector2(newWid, newHei);//锚点必须合并才有效
    }
}
