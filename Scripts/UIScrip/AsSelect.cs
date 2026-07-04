using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AsSelect : MonoBehaviour
{
    public static AsSelect instance;
    public static Group group=Group.NoGroup;
    public Group Group
    {
        get { return group; }
        set
        {
            group = value;
            SelectManager.asList.gameObject.SetActive(false);
            if (group==Group.NoGroup)
            {
                My.MyAsName = "";
                asImage.sprite = defSpr;
                groupData = null;
                return;
            }
            mdList = new List<MonsterData>();
            foreach (GroupData gd in GameManager.instance.groupList.groups)
            {
                //将可以作为外援的怪兽添加进List
                if (gd.group == group)
                {
                    groupData = gd;
                    continue;
                }
                if (gd.group == Group.SP || gd.group == Group.Fusion)//特殊召唤怪兽不能作为外援
                { continue; }
                foreach (MonsterData monsterData in gd.monsters)
                {
                    if (monsterData.level < 3)
                    { mdList.Add(monsterData); }
                }
            }
            if (My.ident == Identity.Null)
            {
                //读取之前保存的外援
                if (PlayerPrefs.HasKey(groupData.name))//如果之前已经保存有外援
                {
                    asIndex = PlayerPrefs.GetInt(groupData.name, 0);
                }
                else//之前无外援
                {
                    asIndex = 0;
                    PlayerPrefs.SetInt(groupData.name, asIndex);
                }
            }
            else//没联网时不读取之前的数据
            { asIndex = 0; }
            //根据读取的数据设定图片、groupData等
            groupData.asMon = mdList[asIndex];
            asImage.sprite = mdList[asIndex].sprite;
            My.MyAsName = groupData.asMon.name;
        }
    }
    public static GroupData groupData = null;
    public static Image asImage;
    public static List<MonsterData> mdList;
    public static int asIndex = 0;
    public Sprite defSpr;//默认图片

    private void Awake()
    {
        instance = this;
        //获取相关引用
        asImage = transform.Find("Assist").GetComponent<Image>();
        //绑定按钮方法
        asImage.sprite = defSpr;
    }
    public static void Reset()
    {
        instance.Group = Group.NoGroup;
        SelectManager.asList.gameObject.SetActive(false);
    }
}
