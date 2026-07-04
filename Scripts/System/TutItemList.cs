using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TutItemList", menuName = "ScriptObject/new TutItemList")]
public class TutItemList : ScriptableObject
{
    public List<TutorItem> items;
}
