using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AsList : MonoBehaviour
{
    private List<AsCell> cells;
    public GameObject cellPref;

    private void Awake()
    {
        cells = new List<AsCell>();
        CreatCell(30);
        GetComponentsInChildren<AsCell>(cells);
        SelectManager.asList = this;
        gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        if (AsSelect.group == Group.NoGroup)
            return;
        foreach (var ce in cells)
        {
            ce.gameObject.SetActive(false);
        }
        for (int i = 0; i < AsSelect.mdList.Count; i++)
        {
            cells[i].gameObject.SetActive(true);
            cells[i].index = i;
            cells[i].asName = AsSelect.mdList[i].name;
            cells[i].ima.sprite = AsSelect.mdList[i].sprite;
        }
    }
    private void CreatCell(int num)
    {
        Transform contTF = transform.Find("Viewport/Content");
        for (int i = 0; i < num; i++)
        {
            GameObject ceObj = Instantiate(cellPref,contTF);
        }
    }
}
