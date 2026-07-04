using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GroupSelect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler//选择阵营按钮
{
    public Group group;
    private AsSelect asSelect;

    private void Start()
    {
        gameObject.GetComponent<Button>().onClick.AddListener(SetGroup);
        asSelect= GameObject.Find("AsSelect").GetComponent<AsSelect>();
    }
    private void SetGroup()
    {
        My.MyGroup = group; 
        asSelect.Group = group;
        SelectManager.SetGroupSprites();
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)//显示说明
    {
        if (group == Group.NoGroup)
            return;
        string monName = "";
        foreach (var monsterData in GameManager.groupDic[group].monsters)
        {
            monName += monsterData.name.Trans() + ",";
        }
        string desKey = string.Format("阵营*{0}*描述", GameManager.groupDic[group].name);
        SelectManager.infoText.text = string.Format("阵营信息模板".Trans(), GameManager.groupDic[group].name.Trans(), desKey.Trans(), monName);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        SelectManager.infoText.text = null;
    }
}
