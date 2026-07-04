using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : BattleMonster
{
    public static new int  maxHealth=5;
    public static int activeTurn = 10;
    public static int sleepTurn = 12;
    public static int damage1 = 6;
    public static int damage2 = 12;
    public static int damage3 = 20;
    public static int damage4 = 15;
    public static int damage5 = 30;
    public static int explodeDama = 3;
    public static int x=4;//炸弹出现的位置
    public static int y=8;
    private float stateCount = 0;
    public bool sleeping = true;
    private SpriteRenderer staSpriteRen;
    private TextMesh staCouText;
    public override MonsterData MonsterData
    {
        get { return monsterData; }
        set
        {
            monsterData = value;
            col = transform.GetComponent<Collider2D>();
            spriteRenderer = transform.Find("sprite").GetComponent<SpriteRenderer>();
            staSpriteRen = transform.Find("StateSpr").GetComponent<SpriteRenderer>();
            frameRen = transform.Find("Frame").GetComponent<SpriteRenderer>();
            hpText = transform.Find("HP").GetComponent<TextMesh>();
            staCouText = transform.Find("StateCount").GetComponent<TextMesh>();
            health = maxHealth;
            SetHpText();
        }
    }
    public override int Health
    {
        get { return health; }
    }
    public override int MaxHP
    {
        get
        {
            return maxHealth;
        }
        set
        {
            maxHealth = value;
            SetHpText();
        }
    }
    public float StateCount 
    {
        get { return stateCount; }
        set
        {
            stateCount = value;
            if (stateCount % 1 == 0)
            {
                staCouText.text = stateCount.ToString();
            }
            if (stateCount <= 0)
            {
                if (sleeping==true)
                {
                    StateCount = activeTurn;
                    sleeping = false;
                    SetInter(true);
                    health = maxHealth;
                    SetHpText();
                    DuelManager.battleMonsters.Add(this);
                    DuelManager.Display1("炸弹已激活".Trans(), Color.red, Vector2.zero);
                }
                else
                {
                    Explode();
                }
            }
        }
    }
    private void Awake()//覆盖掉父类的Awake
    {
        
    }
    private void Start()
    {

    }
    private void OnMouseEnter()
    {
        if (DuelManager.summonMonObj != null)
            return;
        //是否显示提示箭头
        if (DuelManager.skill != Skill.Null)
        {
            if (GameManager.skillDic[DuelManager.skill].useArrow && interact)
            { DuelManager.instance.arrow.transform.position = transform.position; }
        }
        else if (DuelManager.homeSkill != HomeSkill.Null)
        {
            if (GameManager.homeSkiDic[DuelManager.homeSkill].useArrow && interact)
            { DuelManager.instance.arrow.transform.position = transform.position; }
        }
        string s = string.Format
            ("炸弹描述模板".Trans(),
            explodeDama );
        DuelManager.SetInfoText(s);
    }
    private void OnMouseUpAsButton()
    {
        //覆盖父类的OnMouseUpAsButton
    }
    public override void SetHP1()
    {
        if (sleeping)
            return;
        int pastHealth = health;
        health += delta;
        int realDel = health - pastHealth;
        if (realDel != 0)
        {
            Color color = Color.black;
            string text = "0";
            if (realDel < 0)
            {
                color = Color.red;
                text = realDel.ToString();
                DamageAnim();
            }
            else if (realDel > 0)
            {
                color = Color.green;
                text = "+" + realDel.ToString();
                RecovAnim(realDel);
            }
            DuelManager.Display2(text, color, transform.position);
        }
        SetHpText();
        if (health <= 0&&sourceMon.Level>0)
        {
            health = 0;
            int homeDamage = 0;
            switch (sourceMon.Level)
            {
                case 1:homeDamage = damage1;break;
                case 2: homeDamage = damage2; break;
                case 3: homeDamage = damage3; break;
                case 4: homeDamage = damage4; break;
                case 5: homeDamage = damage5; break;
            }
            if(sourceMon.MyMonster)
            { DuelManager.OppHome.SetHP(this, -homeDamage); }
            else
            { DuelManager.MyHome.SetHP(this, -homeDamage); }
            sourceMon.Dead();
            DuelManager.AddLogText(string.Format("炸弹休眠模板A".Trans(), sourceMon.Name));
        }
    }
    public override void TurnState()
    {
        StateCount -= 0.5f;
    }
    public void Sleep()
    {
        StateCount = sleepTurn;
        sleeping = true;
        SetInter(false);
        DuelManager.battleMonsters.Remove(this);
        health = 0;
        SetHpText();
    }
    public void Explode()
    {
        for (int i = DuelManager.battleMonsters.Count-1; i >= 0; i--)
        {
            if(DuelManager.battleMonsters[i].Level>0)
            { DuelManager.battleMonsters[i].Dead(); }
        }
        List<BattleMonster> bmList = new List<BattleMonster> { DuelManager.MyHome, DuelManager.OppHome };
        SetHPMulti(bmList, this, -explodeDama);
        DuelManager.PlayFAnim(GameManager.instance.deadAnimPref, transform.position);
    }
    public void SyncState(bool sleep,float count)
    {
        stateCount = count;
        staCouText.text = Mathf.CeilToInt(stateCount).ToString();
        if (sleep)
        {
            sleeping = true;
            SetInter(false);
            DuelManager.battleMonsters.Remove(this);
        }
        else
        {
            sleeping = false;
            SetInter(true);
            DuelManager.battleMonsters.Add(this);
        }
    }
}
