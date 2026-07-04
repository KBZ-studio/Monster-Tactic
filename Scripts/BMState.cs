using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BMState
{
    private BattleMonster bm;
    private State state;
    private float count;//剩余回合
    private SpriteRenderer sprRen;//状态图片

    public State State
    {
        get { return state; }
        set
        {
            state = bm.stateEffect(value);
            if (state == State.Null)
            {
                Count = 0;
                return;
            }
            sprRen.sprite = GameManager.stateSprDic[state];
            //自动缩放
            float sizeX = 0.35f;
            float sizeY = 0.35f;
            float xSca = sizeX / sprRen.sprite.bounds.size.x;
            float ySca = sizeY / sprRen.sprite.bounds.size.y;
            sprRen.transform.localScale = new Vector2(xSca, ySca);
        }
    }
    public float Count
    {
        get { return count; }
        set
        {
            float pastCount = count;
            count = value;
            if (count % 1 == 0.5)
            {
                GameManager.stateDic[state].TurnEff(bm);
            }
            if(count<=0)
            {
                count = 0;
                sprRen.sprite = null;
                state = State.Null;
            }
            if(pastCount<count&&State!=State.Null)//状态特效
            { DuelManager.StateAnim(State, 0.7f, bm); }
        }
    }

    public BMState(SpriteRenderer spriteRen,BattleMonster battleMonster)
    {
        state = State.Null;
        count = 0;
        sprRen = spriteRen;
        bm = battleMonster;
        spriteRen.GetComponent<StateSpr>().bmState = this;
    }

    public void SyncState(State st,float cou)//同步战况时使用
    {
        state = st;
        if (state == State.Null)
        {
            count = 0;
            sprRen.sprite = null;
            return;
        }
        sprRen.sprite = GameManager.stateSprDic[state];
        //自动缩放
        float sizeX = 0.35f;
        float sizeY = 0.35f;
        float xSca = sizeX / sprRen.sprite.bounds.size.x;
        float ySca = sizeY / sprRen.sprite.bounds.size.y;
        sprRen.transform.localScale = new Vector2(xSca, ySca);
        count = cou;
    }
}
