using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OSPan : MonoBehaviour
{
    private Slider enerSli;
    private Slider cashSli;
    private Slider exHPSli;
    private Button startBtn;

    private void Awake()
    {
        enerSli = transform.Find("Energy").GetComponentInChildren<Slider>();
        cashSli = transform.Find("Cash").GetComponentInChildren<Slider>();
        exHPSli = transform.Find("ExHP").GetComponentInChildren<Slider>();
        startBtn = transform.Find("Start").GetComponent<Button>();
        startBtn.onClick.AddListener(OnStart);
        OnReset();
    }
    void OnReset()
    {
        enerSli.value = WConfig.enerDef;
        cashSli.value = WConfig.cashDef;
        exHPSli.value = WConfig.exHPDef;
    }
    void OnStart()
    {
        DuelConfig.startEnergy = (int)enerSli.value;
        DuelConfig.startCash = (int)cashSli.value;
        DuelConfig.exHomeHP = (int)exHPSli.value;
        My.ident = Identity.Pract;
        SceneManager.LoadScene("select");
    }
}
