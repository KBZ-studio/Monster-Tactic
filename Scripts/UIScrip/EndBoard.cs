using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndBoard : MonoBehaviour
{
    public static EndBoard instance;
    public Text resultText;
    public Text killText;
    public Text perishText;
    public Text turnText;
    public Text scChTxt;//分数变化
    public GameObject scPan;
    public Button exitBtn;
    public Button saveTpBtn;

    private void Awake()
    {
        instance = this;
        scPan = transform.Find("Score").gameObject;
        resultText = transform.Find("Result/ReText").GetComponent<Text>();
        killText= transform.Find("KillCount").GetComponent<Text>();
        perishText = transform.Find("PerishCount").GetComponent<Text>();
        turnText = transform.Find("TurnCount").GetComponent<Text>();
        scChTxt = transform.Find("Score/ScCha").GetComponent<Text>();
        exitBtn = transform.Find("ExitBtn").GetComponent<Button>();
        saveTpBtn = transform.Find("SaveTpBtn").GetComponent<Button>();
        exitBtn.onClick.AddListener(ExitClick);
        saveTpBtn.onClick.AddListener(OnSaveTp);
    }
    private void OnEnable()
    {
        scPan.SetActive(true);
        saveTpBtn.gameObject.SetActive(true);
        if (My.ident != Identity.Duelist)
        { scPan.SetActive(false); }
        if (My.ident != Identity.Duelist && My.ident != Identity.Pract)//如果模式不对则禁用SaveTp
        { saveTpBtn.gameObject.SetActive(false); }
    }
    private void ExitClick()
    {
        if(My.duelMode!=DuelMode.Room)
        {
            if(P2PManager.curLobID!=0)
            {
                P2PManager.SafeLeave();
            }
            SceneManager.LoadScene("mainMenu");
        }
        else if (My.ident == Identity.Duelist)
        { SceneManager.LoadScene("room"); }
    }
    private void OnSaveTp()
    {
        DuelManager.instance.tapePanel.gameObject.SetActive(true);
    }
}
