using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateBase
{
    private State state;
    public State State
    {
        get { return state; }
        set
        {
            state = value;
            GameManager.stateDic.Add(state, this);
        }
    }
    public string name;
    public string descrip;
    public bool offAttack=false;
    public bool offSkill = false;
    public bool offMove = false;
    public virtual int AtkEff(int atk)
    {
        return atk;
    }
    public virtual int FocusEff(int focus)
    {
        return focus;
    }
    public virtual int SpeedEff(int speed)
    {
        return speed;
    }
    public virtual int HealthEff(int pastHp,int newHp)
    {
        return newHp;
    }
    public virtual void TurnEff(BattleMonster bm)//每经过一回合触发一次
    {

    }
}
