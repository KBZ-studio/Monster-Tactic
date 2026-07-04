using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Steamworks;
using System.IO;

public class MenuManager : MonoBehaviour
{
    public GameObject leftPan;
    public GameObject rightPan;
    public GameObject optPan;
    public GameObject tcpPan;
    public GameObject recordPan;
    public GameObject matchPan;
    private Button collectBtn;
    public static GameObject stLoBarPref;
    public static Text verText;//版本号
    public static MenuManager instance;

    private void Awake()
    {
        instance = this;
        verText = GameObject.Find("Version").GetComponent<Text>();
        verText.text = "ver" + GameManager.version;
        collectBtn = GameObject.Find("CollectBtn").GetComponent<Button>();
        collectBtn.onClick.AddListener(OnCollect);
        stLoBarPref = Resources.Load<GameObject>("Prefabs/LobBar");//这句必须放在一进场景的Awake里不然无法本地化
        GameManager.tipMark.gameObject.SetActive(false);
        P2PManager.Init();
        My.ident = Identity.Null;
        My.duelMode = DuelMode.Null;
        My.id = 0;
        My.pos1AI = false;
        My.pos2AI = false;
        SoundManager.PlayBGM(SoundManager.instance.bgmMenu);
    }
    private void Start()
    {
        leftPan.SetActive(true);
        if (GameManager.GetLastSceName(2) == "select")//从匹配面板进入select再返回MM
        {
            matchPan.SetActive(true);
            matchPan.transform.SetParent(instance.rightPan.transform);
        }
    }
    void OnCollect()
    { SceneManager.LoadScene("gallery"); }
}
