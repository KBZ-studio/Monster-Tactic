using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Group", menuName = "ScriptObject/new Group")]
public class GroupData : ScriptableObject
{
    public Group group;
    public Sprite sprite;//基地图
    public Sprite SymbolSpr;//国旗
    public new string name;
    public int homeHealth = 15;
    public GroupType type;
    [TextArea]
    public string descrip;
    public List<MonsterData> monsters;
    public MonsterData asMon;//外援
}
