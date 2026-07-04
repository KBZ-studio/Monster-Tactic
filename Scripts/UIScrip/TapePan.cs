using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;

public class TapePan : MonoBehaviour
{
    public static TapePan instance;
    private List<TapeBar> bars;
    public GameObject barPref;
    public bool isSavePan;//是保存面板还是播放面板
    private Transform barParent;//bar的父级
    [HideInInspector] 
    public InputField inField;
    private Button saveBtn;//保存录像
    private Button playBtn;//播放录像
    private Button delBtn;//删除录像
    private Button cancelBtn;//取消

    private void Awake()
    {
        instance = this;
        bars = new List<TapeBar>();
        inField = transform.Find("InputField").GetComponent<InputField>();
        delBtn = transform.Find("Delete").GetComponent<Button>();
        cancelBtn = transform.Find("Cancel").GetComponent<Button>();
        barParent = transform.Find("TpList/Viewport/Content");
        if (isSavePan)
        {
            saveBtn = transform.Find("Save").GetComponent<Button>();
            saveBtn.onClick.AddListener(OnSave); 
        }
        else
        {
            playBtn = transform.Find("Play").GetComponent<Button>();
            playBtn.onClick.AddListener(OnPlay);
        }
        delBtn.onClick.AddListener(OnDelete);
        cancelBtn.onClick.AddListener(OnCancel);

        string[] names = Directory.GetFiles(Application.dataPath);
        List<string> names2 = new List<string>();
        foreach (var n1 in names)
        {
            names2.Add(n1.Replace(Application.dataPath + "\\", ""));
        }
        List<string> tapeNames = new List<string>();
        foreach (var n2 in names2)
        {
            if (n2.Contains(".dtp"))
            { tapeNames.Add(n2.Replace(".dtp", "")); }
        }
        foreach (var tn in tapeNames)//根据已有的录像名称生成bar
        {
            GameObject barObj = Instantiate(barPref, barParent);
            TapeBar tapeBar = barObj.GetComponent<TapeBar>();
            tapeBar.txt.text = tn;
            bars.Add(tapeBar);
        }
    }
    private void OnSave()
    {
        if(inField.text=="")
        {
            GameManager.expPanel1.Warn("名字不能为空".Trans());
            return;
        }
        if(inField.text.Length>10)
        {
            GameManager.expPanel1.Warn("名字太长".Trans());
            return;
        }
        if (bars.Any(bar => bar.txt.text == inField.text))//若检测到有相同名称的文件，则显示是否覆盖的询问框
        {
            GameManager.askPanel.gameObject.SetActive(true);
            GameManager.askPanel.SetPan("录像覆盖询问".Trans(), OnSaveYes, OnSaveNo);
            return;
        }
        if (bars.Count >= 30)
        {
            GameManager.expPanel1.Warn("录像数量提示".Trans());
            return;
        }
        if(DuelManager.SaveTape(inField.text))
        { GameManager.expPanel1.Warn("保存成功".Trans()); }
        gameObject.SetActive(false);
        EndBoard.instance.saveTpBtn.interactable = false;
    }
    private void OnDelete()
    {
        if (!bars.Any(bar => bar.txt.text == inField.text))//若没有同名录像
        {
            GameManager.expPanel1.Warn("录像名称提示".Trans());
            return;
        }
        GameManager.askPanel.gameObject.SetActive(true);
        GameManager.askPanel.SetPan(inField.text + "删除录像询问".Trans(), OnDelYes, OnDelNo);
    }
    private void OnCancel()
    {
        gameObject.SetActive(false);
    }
    private void OnPlay()
    {
        //判断是否能播放
        string fileName = inField.text + ".dtp";
        string path = Application.dataPath + "/" + fileName;
        if (!File.Exists(path))
        {
            GameManager.expPanel1.Warn(inField.text + "不存在".Trans());
            return;
        }
        Tape tape = null;
        StreamReader sr = new StreamReader(path);
        string jsonStr = sr.ReadToEnd();//从数据流的当前位置（起点）读取至末尾
        tape = JsonConvert.DeserializeObject<Tape>(jsonStr);
        sr.Close();
        if (tape == null)
            return;
        if(tape.version!=GameManager.version)
        {
            GameManager.expPanel1.Warn("录像版本提示".Trans());
            return;
        }
        //同步参数、改变Ident
        DuelManager.shopItems1 = tape.shopItems1;
        DuelManager.shopItems2 = tape.shopItems2;
        DuelManager.marketQue = tape.marketQue;
        My.firstPosition = tape.firstPos;
        My.group1 = tape.group1;
        My.group2 = tape.group2;
        My.asName1 = tape.asName1;
        My.asName2 = tape.asName2;
        My.homeSki1 = tape.homeSki1;
        My.homeSki2 = tape.homeSki2;
        DuelConfig.startEnergy = tape.ener;
        DuelConfig.startCash = tape.cash;
        DuelConfig.exHomeHP = tape.exHP;
        My.ident = Identity.RePlay;
        RPDManager.tape = tape;
        SceneManager.LoadScene("duel");
    }
    private void OnSaveYes()
    {
        GameManager.askPanel.gameObject.SetActive(false);
        if (DuelManager.SaveTape(inField.text))
        { GameManager.expPanel1.Warn("保存成功".Trans()); }
        gameObject.SetActive(false);
        EndBoard.instance.saveTpBtn.interactable = false;
    }
    private void OnSaveNo()
    {
        GameManager.askPanel.gameObject.SetActive(false);
    }
    private void OnDelYes()
    {
        string path = Application.dataPath + "/" + inField.text + ".dtp";
        if (!File.Exists(path))
        {
            NetManager.AddPrint("errorDelYes");
            GameManager.askPanel.gameObject.SetActive(false);
            return; 
        }
        File.Delete(path);//删除文件
        for (int i = bars.Count - 1; i >= 0; i--)
        {
            if(bars[i].txt.text == inField.text)//删除bar
            {
                Destroy(bars[i].gameObject);
                bars.Remove(bars[i]);
                break;
            }
        }
        GameManager.expPanel1.Warn("删除成功".Trans());
        GameManager.askPanel.gameObject.SetActive(false);
    }
    private void OnDelNo()
    {
        GameManager.askPanel.gameObject.SetActive(false);
    }
}
