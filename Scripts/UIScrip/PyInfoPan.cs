using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PyInfoPan : MonoBehaviour
{
    public static PyInfoPan instance;
    public GameObject scSet1;
    public GameObject wsSet1;
    public GameObject scSet2;
    public GameObject wsSet2;
    public Text nameTxt1;
    public Text scTxt1;
    public Text winStTxt1;
    public Text nameTxt2;
    public Text scTxt2;
    public Text winStTxt2;
    public Button closeBtn;

    private void Awake()
    {
        instance = this;
        closeBtn.onClick.AddListener(OnClose);
        if (My.ident == Identity.RePlay)
        {
            scSet1.SetActive(false);
            wsSet1.SetActive(false);
            scSet2.SetActive(false);
            wsSet2.SetActive(false);
        }
    }
    private void OnEnable()
    {
        if(My.ident==Identity.RePlay)
        {
            nameTxt1.text = RPDManager.tape.name1;
            nameTxt2.text = RPDManager.tape.name2;
        }
        else if(My.ident == Identity.Duelist)
        {
            if(My.pos==1)
            {
                nameTxt1.text= My.name.FiltName(GameConfig.bloMyNa);
                scTxt1.text = My.Score.ToString();
                winStTxt1.text=My.WinStreak.ToString();
                Player oppPlayer = GameManager.SearchPlayer(My.oppID);
                if (oppPlayer == null)
                    return;
                nameTxt2.text = oppPlayer.name.FiltName(GameConfig.bloOthNa);
                scTxt2.text = oppPlayer.score.ToString();
                winStTxt2.text = oppPlayer.winStreak.ToString();
            }
            else
            {
                nameTxt2.text = My.name.FiltName(GameConfig.bloMyNa);
                scTxt2.text = My.Score.ToString();
                winStTxt2.text = My.WinStreak.ToString();
                Player oppPlayer = GameManager.SearchPlayer(My.oppID);
                if (oppPlayer == null)
                    return;
                nameTxt1.text = oppPlayer.name.FiltName(GameConfig.bloOthNa);
                scTxt1.text = oppPlayer.score.ToString();
                winStTxt1.text = oppPlayer.winStreak.ToString();
            }
        }
        else
        { gameObject.SetActive(false); }
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
}
