using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HSSelect : MonoBehaviour
{
    public static HSSelect instance;
    public static Button upBtn;
    public static Button downBtn;
    private static Image hsImage;
    private static int hsIndex = 0;

    private void Awake()
    {
        instance = this;
        //获取相关引用
        upBtn = transform.Find("Last").GetComponent<Button>();
        downBtn = transform.Find("Next").GetComponent<Button>();
        hsImage = transform.Find("HS").GetComponent<Image>();
        //绑定按钮方法
        upBtn.onClick.AddListener(OnUpClick);
        downBtn.onClick.AddListener(OnDownClick);
    }
    private void Start()
    {
        //设置默认的基地技能
        My.MyHomeSki = GameManager.instance.hsSprites[hsIndex].hs;
        hsImage.sprite = GameManager.instance.hsSprites[hsIndex].sprite;
    }
    private void OnUpClick()
    {
        //改Index
        if (hsIndex > 0)
        { hsIndex--; }
        else
        { hsIndex = GameManager.instance.hsSprites.Count - 1; }
        //同步数据
        My.MyHomeSki = GameManager.instance.hsSprites[hsIndex].hs;
        //同步图片
        hsImage.sprite = GameManager.instance.hsSprites[hsIndex].sprite;
    }
    private void OnDownClick()
    {
        //改Index
        if (hsIndex < GameManager.instance.hsSprites.Count - 1)
        { hsIndex++; }
        else
        { hsIndex = 0; }
        //同步数据
        My.MyHomeSki = GameManager.instance.hsSprites[hsIndex].hs;
        //同步图片
        hsImage.sprite = GameManager.instance.hsSprites[hsIndex].sprite;
    }
    public static void Reset()
    {
        hsIndex = 0;
        My.MyHomeSki = GameManager.instance.hsSprites[hsIndex].hs;
        hsImage.sprite = GameManager.instance.hsSprites[hsIndex].sprite;
    }
}
