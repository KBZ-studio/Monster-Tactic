using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WConfig : MonoBehaviour
{
    private Slider timeSli;
    private Slider enerSli;
    private Slider cashSli;
    private Slider exHPSli;
    private Button resetBtn;//参数重设默认值
    private Button confBtn;
    private InputField passIF;//密码
    public static int time=50;
    public static int ener=5;
    public static int cash=9;
    public static int exHP=10;
    public static string password;
    //默认值
    public const int timeDef = 50;
    public const int enerDef = 5;
    public const int cashDef = 9;
    public const int exHPDef = 10;

    private void Awake()
    {
        timeSli = transform.Find("Time").GetComponentInChildren<Slider>();
        enerSli = transform.Find("Energy").GetComponentInChildren<Slider>();
        cashSli = transform.Find("Cash").GetComponentInChildren<Slider>();
        exHPSli = transform.Find("ExHP").GetComponentInChildren<Slider>();
        resetBtn = transform.Find("Reset").GetComponent<Button>();
        confBtn = transform.Find("Confirm").GetComponent<Button>();
        passIF = transform.Find("Pass").GetComponentInChildren<InputField>();
        resetBtn.onClick.AddListener(OnReset);
        confBtn.onClick.AddListener(OnConfirm);
        Init();
    }
    void Init()
    {
        timeSli.value = time;
        enerSli.value = ener;
        cashSli.value = cash;
        exHPSli.value = exHP;
        passIF.text = password;
    }
    void OnReset()
    {
        timeSli.value = timeDef;
        enerSli.value = enerDef;
        cashSli.value = cashDef;
        exHPSli.value = exHPDef;
    }
    void OnConfirm()
    {
        time = (int)timeSli.value;
        ener = (int)enerSli.value;
        cash = (int)cashSli.value;
        exHP = (int)exHPSli.value;
        password = passIF.text;
        gameObject.SetActive(false);
    }
}
