using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HomeSkiBase 
{
    private HomeSkill homeSki = HomeSkill.Null;
    public HomeSkill HomeSki
    {
        get { return homeSki; }
        set
        {
            homeSki = value;
            GameManager.homeSkiDic.Add(homeSki, this);
        }
    }
    public string name;
    public string descrip;
    public int cost = 0;
    public bool useArrow = true;
    public List<Coord> coords;//发送Msg时使用
    public BattleMonster targetMonster;
    public Grid targetGrid;
    public void Sound()
    {
        SoundManager.PlaySE(SoundManager.instance.skillSE);
    }
    public virtual bool CanUse()
    {
        return CheckHP(cost);
    }
    public virtual void Init()
    {
        coords = new List<Coord>();
        targetMonster = null;
        targetGrid = null;
    }
    public virtual void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            DuelManager.targetCollider = SkillBase.GetColl(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        }
    }
    public virtual bool Check()
    {
        return true;
    }
    public virtual void AddCod()
    {

    }
    public virtual void SyncEffect(int pos,List<Coord> coords)
    {
        Sound();
        SyncEffect1(pos,coords);
    }
    public virtual void SyncEffect1(int pos, List<Coord> coords)
    {

    }
    public static bool CheckHP(int threshold)
    {
        if (DuelManager.MyHome.Health > threshold)
            return true;
        else
            return false;
    }
}
