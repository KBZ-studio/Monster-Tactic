using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    private Text text;
    private Image circleB; //通常时间计时环
    private Image circleR; //紧急时间计时环

    private void Awake()
    {
        //获取引用
        text = transform.Find("Secs").GetComponent<Text>();
        circleB = transform.Find("CircleB").GetComponent<Image>();
        circleR = transform.Find("CircleR").GetComponent<Image>();
        circleB.fillAmount = 1;
        circleR.fillAmount = 1;
    }
    public void SetTimer(float secs,float exTime=-1)//根据剩余时间设置文本、红环和蓝环
    {
        if (secs >= 0)
        {
            text.color = Color.magenta;
            text.text = secs.ToString();
            circleB.fillAmount =secs / DuelConfig.turnTime;
        }
        else if(secs == -10)//敌方行动
        {
            text.color = Color.magenta;
            text.text = "行动".Trans(); 
        }
        else if (secs == -20)//我方等待
        {
            text.color = Color.white;
            text.text = "等待".Trans();
        }

        if(secs==-1&&exTime>=0)//用完通常时间，正在用紧急时间
        {
            text.color = Color.red;
            text.text = exTime.ToString();
            circleR.fillAmount = exTime / DuelConfig.maxExTime;
        }
    }
    public void ReTimer(string str)//将计时环恢复成满状态
    {
        text.color = Color.white;
        text.text = str;
        circleB.fillAmount = 1;
    }
}
