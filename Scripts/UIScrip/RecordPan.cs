using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecordPan : MonoBehaviour
{
    public static RecordPan instance;
    public GameObject dhBarPref;
    public List<GameObject> pans;//两个List的元素必须一一对应
    public List<PanSwt> switches;

    private Text scoreText;
    private Text winText;
    private Text loseText;
    private Text winSkText;
    private Text winSkMText;

    private Transform dhParent;

    private void Awake()
    {
        instance = this;
        scoreText = transform.Find("Pan1/Score/Value").GetComponent<Text>();
        winText = transform.Find("Pan1/Win/Value").GetComponent<Text>();
        loseText = transform.Find("Pan1/Lose/Value").GetComponent<Text>();
        winSkText = transform.Find("Pan1/WinSk/Value").GetComponent<Text>();
        winSkMText = transform.Find("Pan1/WinSkM/Value").GetComponent<Text>();

        dhParent = transform.Find("Pan2/List/DHbars");
        for (int i = 0; i < switches.Count; i++)
        {
            switches[i].index = i;
        }
    }
    private void Start()
    {
        pans[0].SetActive(true);
        pans[1].SetActive(false);
        switches[0].btn.interactable = false;
    }
    private void OnEnable()
    {
        scoreText.text = My.Score.ToString();
        winText.text = My.winTime.ToString();
        loseText.text = My.loseTime.ToString();
        winSkText.text = My.WinStreak.ToString();
        winSkMText.text = My.winStreakM.ToString();
        
        for (int i = dhParent.childCount - 1; i >= 0; i--)//先清空dhParent的所有子物体
        {
            Destroy(dhParent.GetChild(i).gameObject);
        }
        for (int i = GameManager.dhList.Count - 1; i >= 0; i--)//生成预制体并设置
        {
            HistoryBar hb = Instantiate(dhBarPref, dhParent).GetComponent<HistoryBar>();
            hb.SetDH(GameManager.dhList[i]);
        }
    }
}
