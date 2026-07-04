using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveBase 
{
    private AutoEffect autoEffect = AutoEffect.Null;
    public AutoEffect AutoEffect
    {
        get { return autoEffect; }
        set 
        {
            autoEffect = value;
            GameManager.autoEffDic.Add(autoEffect, this);
        }
    }
    public string descrip="";
    public int worth = 0;//供AI判断价值用
    public virtual void Effect(BattleMonster bm)
    {

    }
}
