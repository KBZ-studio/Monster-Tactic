using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 无法使用instance单例，因为无法挂到gameObject上
/// </summary>
[CreateAssetMenu(fileName = "GroupList", menuName = "ScriptObject/new GroupList")]
public class GroupList : ScriptableObject
{
    public GroupData[] groups;
}
