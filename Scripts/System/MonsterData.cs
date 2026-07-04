using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Monster", menuName = "ScriptObject/new Monster")]
public class MonsterData : ScriptableObject
{
    public new string name;
    public int id;//每种怪兽的唯一识别号
    public int atk = 0;
    public int focus = 0;
    public int speed = 0;
    public int health;
    public int sumEner=0;//召唤的能量需求
    public int level;
    public AutoEffect deSkill = AutoEffect.Null;
    public AutoEffect bornSkill = AutoEffect.Null;
    public List<Skill> skills;
    public List<string> materials;//融合素材
    public Group group;
    public Sprite sprite;
}
