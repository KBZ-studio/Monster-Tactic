using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EndlessManager : MonoBehaviour
{
    public static EndlessManager instance;
    public static GameObject bagPan;
    public static GameObject shopPan;
    public static int floor;//当前层数
    public static int money;//纸币数
    public static Group group;//所选阵营
    public static HomeSkill hs;//所选基地技能
    public static string asName;//所选外援
    public static int hp;//基地血量
    public static int energy;//能量
    public static int cash;//金币
    public static int oppHpDelta;//对手血量受到的负面影响
    public static int oppEnerDelta;//对手能量受到的负面影响
    public static int oppCashDelta;//对手金币受到的负面影响
    public static EdItem selectItem;//当前操作的物品
    public static GameObject logPan;
    public static GameObject btnsPan;//下方的按钮组
    public static Text logText;
    public static Button itemBtn;//打开背包
    public static Button talkBtn;//对话
    public static Button duelBtn;//开始当前层的战斗
    public static Button quitBtn;//退出无尽模式
    //当前层的对话的序号

    private void Awake()
    {
        instance = this;
        btnsPan = GameObject.Find("BtnPan");
        logPan = GameObject.Find("LogPan");
        logText = logPan.transform.GetComponent<Text>();
        itemBtn = btnsPan.transform.Find("Item").GetComponent<Button>();
        talkBtn = btnsPan.transform.Find("Talk").GetComponent<Button>();
        duelBtn = btnsPan.transform.Find("Duel").GetComponent<Button>();
        quitBtn = btnsPan.transform.Find("Quit").GetComponent<Button>();
        itemBtn.onClick.AddListener(OpenBag);
        talkBtn.onClick.AddListener(Talk);
        duelBtn.onClick.AddListener(StartDuel);
        quitBtn.onClick.AddListener(Quit);
    }
    //开局时要重置相关参数
    //设置对战开始时的基地血量、能量、金币
    //开战方法（开战按钮绑定的方法）
    //对话方法
    //退出方法
    public static void Dialogue()
    {
        //激活文字区域
        //显示当前层数、血量等属性
        //随机抽取对话并显示
        //在对应位置显示对应立绘
    }
    public static void ShowLog(string s)
    {
        logPan.SetActive(true);
        logText.text = s;
    }
    public static void EnterNextFloor()
    {
        oppHpDelta = 0;
        oppEnerDelta = 0;
        oppCashDelta = 0;
        floor += 1;
        //关掉使用/购买窗口
        //重置菜单按钮的交互状态
        //特效
    }
    public static void OpenBag()
    {
        Bag.instance.gameObject.SetActive(true);//打开背包窗口
        btnsPan.SetActive(false);//禁用菜单按钮
    }
    public static void Talk()
    {
        //根据当前情况随机抽一条对话，显示对话UI，然后根据对话的初始序号进行显示
        //禁用菜单按钮
    }
    public static void StartDuel()
    {

    }
    public static void Quit()
    {
        //保存数据
        //回到mainManu
    }
    public static void OpenShop()
    {
        //关闭使用窗口
        //打开购买窗口
    }
}
