using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BMInfo
{
    public int posX;
    public int posY;
    public int ownerPos;
    public int level;
    public string name;
    public int health;
    public int maxHealth;
    public int damage;
    public int speed;
    public int hitBaCount = 1;
    public int hbCost = 1;
    public List<Skill> skills;
    public State[] sts;
    public float[] stCounts;
    public Item equip;
    public bool sleeping;//用于炸弹

    public BMInfo()
    {
        sts = new State[BattleMonster.stateCapa];
        stCounts = new float[BattleMonster.stateCapa];
    }
}
