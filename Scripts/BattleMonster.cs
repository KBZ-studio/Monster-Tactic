using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BattleMonster : MonoBehaviour
{
    protected MonsterData monsterData;
    public virtual MonsterData MonsterData
    {
        get { return monsterData; }
        set
        {
            monsterData = value;
            col = transform.GetComponent<Collider2D>();
            spriteRenderer = transform.Find("sprite").GetComponent<SpriteRenderer>();
            frameRen = transform.Find("Frame").GetComponent<SpriteRenderer>();
            hitBackRen = transform.Find("HitBack").GetComponent<SpriteRenderer>();
            actCouRen= transform.Find("ActCou").GetComponent<SpriteRenderer>();
            moveCouRen = transform.Find("MoveCou").GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = monsterData.sprite;
            maxHealth = monsterData.health;
            health = monsterData.health;
            atk = monsterData.atk;
            focus = monsterData.focus;
            speed = monsterData.speed;
            hpText = transform.Find("HP").GetComponent<TextMesh>();
            skills = Tool.DuplicateList(monsterData.skills);
            SetHpText();
        }
    }
    public Collider2D col;
    public TextMesh hpText;
    public SpriteRenderer spriteRenderer;
    public SpriteRenderer frameRen;//外框
    public SpriteRenderer hitBackRen;//反击指示灯
    public SpriteRenderer actCouRen;//行动机会指示灯
    public SpriteRenderer moveCouRen;//移动机会指示灯
    public int posX;
    public int posY;
    public bool interact = true;
    public static int posZ = -3;//Z必须要比Grid的Z小，不然碰撞体会被遮挡

    //动画专用参数
    public Sequence seq;
    public BattleMonster sourceMon;
    public Skill sourceSkill;
    public int delta;
    public int endValue;

    public int ownerPos;//归属玩家的位置
    public bool MyMonster
    {
        get
        {
            if(ownerPos==My.pos)
            { return true; }
            else
            { return false; }
        }
        set
        {
            if(value==true)
            { ownerPos = My.pos; }
            else
            { ownerPos = My.pos==1?2:1; }
        }
    }
    public int Level
    {
        get { return monsterData.level; }
    }
    public string Name
    {
        get { return monsterData.name.Trans(); }
    }
    protected int health;
    public virtual int Health
    {
        get { return health; }
    }
    public int maxHealth;//自身的生命上限
    public virtual int MaxHP
    {
        get
        {
            int maxHP = maxHealth;
            if (equip.Item != Item.Null)
            { maxHP += GameManager.itemDic[equip.Item].maxHpBonus; }
            return maxHP;
        }
        set
        {
            maxHealth = value;
            SetHpText();
        }
    }
    public int atk;
    public int RealAtk
    {
        get
        {
            int dam = this.atk;
            if (equip.Item != Item.Null)
            {
                dam += GameManager.itemDic[equip.Item].atkBonus;
                dam = GameManager.itemDic[equip.Item].AtkForm(this, dam);
            }
            foreach (var bmSt in bmSts)
            {
                dam = GameManager.stateDic[bmSt.State].AtkEff(dam);//特定伤害的技能是否会受影响虚化、弱化的影响？
            }
            return dam;
        }
        set { atk = value; }
    }
    public int focus;
    public int RealFocus
    {
        get
        {
            int fc = focus;
            if (equip.Item != Item.Null)
            {
                fc += GameManager.itemDic[equip.Item].fcBonus;
                fc = GameManager.itemDic[equip.Item].FocusForm(this, fc);
            }
            foreach (var bmSt in bmSts)
            {
                fc = GameManager.stateDic[bmSt.State].FocusEff(fc);
            }
            return fc;
        }
        set
        { focus = value; }
    }
    public int speed;
    public int RealSpeed
    {
        get
        {
            int sp = speed;
            if (equip.Item != Item.Null)
            {
                sp += GameManager.itemDic[equip.Item].spBonus;
                sp = GameManager.itemDic[equip.Item].SpeedForm(this, sp);
            }
            foreach (var bmSt in bmSts)
            {
                sp = GameManager.stateDic[bmSt.State].SpeedEff(sp);
            }
            return sp;
        }
        set { speed = value; }
    }
    private int actCount = 0;//行动机会
    public int ActCount
    {
        get { return actCount; }
        set
        {
            if (Level <= 0)
                return;
            actCount = value;
            if (actCount <= 0)
            { actCouRen.gameObject.SetActive(false); }
            else
            { actCouRen.gameObject.SetActive(true); }
        }
    }
    private int moveCount = 0;//移动机会
    public int MoveCount
    {
        get { return moveCount; }
        set
        {
            if (Level <= 0)
                return;
            moveCount = value;
            if (moveCount <= 0)
            { moveCouRen.gameObject.SetActive(false); }
            else
            { moveCouRen.gameObject.SetActive(true); }
        }
    }
    private int hitBaCount = 1;//反击机会
    public int hbCost = 1;//每次反击所消耗的反击机会
    public int HBCost
    {
        get
        {
            int hbCo = hbCost;
            if (equip.Item != Item.Null)
            { hbCo += GameManager.itemDic[equip.Item].hbCostBonus; }
            return hbCo;
        }
        set { hbCost = value; }
    }
    public virtual int HitBaCount
    {
        get { return hitBaCount; }
        set
        {
            hitBaCount = value;
            if (hitBaCount <= 0)
            {
                hitBaCount = 0;
                hitBackRen.gameObject.SetActive(false); 
            }
            else
            { hitBackRen.gameObject.SetActive(true); }
        }
    }
    public static int stateCapa = 2;//状态的数量上限
    public BMState[] bmSts;
    public List<Skill> skills;
    public BMEquip equip;//装备

    private void Awake()
    {
        equip = new BMEquip(transform.Find("EquipSpr").GetComponent<SpriteRenderer>(), this);
        bmSts = new BMState[stateCapa];
        bmSts[0] = new BMState(transform.Find("StateSpr1").GetComponent<SpriteRenderer>(), this);
        bmSts[1] = new BMState(transform.Find("StateSpr2").GetComponent<SpriteRenderer>(), this);
    }
    private void OnMouseEnter()
    {
        if (EventSystem.current.IsPointerOverGameObject())//防止穿透UI
            return;
        if (DuelManager.summonMonObj != null)
            return;
        //是否显示提示箭头
        if(Time.time-DuelManager.effectTime>=1)
        {
            if (DuelManager.skill == Skill.Null && DuelManager.homeSkill == HomeSkill.Null)
            {
                if (MyMonster && DuelManager.MyTurn && (actCount > 0 || moveCount > 0) && interact)
                { DuelManager.instance.arrow.transform.position = transform.position; }
                else if(DuelManager.selectItem != Item.Null&& interact)
                {
                    DuelManager.instance.arrow.transform.position = transform.position;
                }
            }
            else if (DuelManager.skill != Skill.Null)
            {
                if (GameManager.skillDic[DuelManager.skill].useArrow && interact)
                { DuelManager.instance.arrow.transform.position = transform.position; }
            }
            else
            {
                if (GameManager.homeSkiDic[DuelManager.homeSkill].useArrow && interact)
                { DuelManager.instance.arrow.transform.position = transform.position; }
            }
        }
        //显示说明
        string skillStr = "";
        if (GetSkills().Count > 0)
        {
            skillStr = "技能".Trans()+":";
            for (int i = 0; i < GetSkills().Count; i++)
            {
                skillStr += string.Format("[{0}]", GameManager.skillDic[GetSkills()[i]].name.Trans());
                if (i >= GetSkills().Count - 1)
                { skillStr += "."; }
                else
                { skillStr += "、"; }
            }
        }
        string stateStr = "";
        if (CalculState() > 0)
        {
            stateStr = "状态".Trans() + ":";
            foreach (var bmSt in bmSts)
            {
                if (bmSt.State == State.Null)
                    continue;
                stateStr += string.Format("[{0}]:{1}。", GameManager.stateDic[bmSt.State].name.Trans(), bmSt.Count);
            }
        }
        string autoStr = "";
        if (monsterData.bornSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "战吼".Trans() + ":" + GameManager.autoEffDic[monsterData.bornSkill].descrip.Trans(); }
        if (monsterData.deSkill != AutoEffect.Null)
        { autoStr += "\r\n" + "亡语".Trans() + ":" + GameManager.autoEffDic[monsterData.deSkill].descrip.Trans(); }
        string s = string.Format("怪兽信息模板B".Trans(), Name, Health, RealAtk, RealFocus, RealSpeed, skillStr, stateStr, autoStr);
        DuelManager.SetInfoText(s);
    }
    private void OnMouseExit()
    {
        DuelManager.instance.arrow.transform.position = GameManager.awayScrVec;
    }
    private void OnMouseUpAsButton()
    {
        if (My.ident == Identity.RePlay || My.ident == Identity.Spectator)
            return;
        if (EventSystem.current.IsPointerOverGameObject())//防止点击UI时穿透
            return;
        if (!interact)
            return;
        if (!MyMonster)
            return;
        if (!DuelManager.MyTurn)
            return;
        if (DuelManager.summonMonObj != null)
            return;
        if (Time.time - DuelManager.effectTime < 1)//刚施完法的瞬间不能选中怪兽
            return;
        if (My.MyAI)
            return;
        if (DuelManager.selectMonster != null)
        {
            if (DuelManager.skill != Skill.Null)
                return;
            DuelManager.selectMonster.frameRen.material = GameManager.instance.sprDefMat;

            DuelManager.instance.skillPanel.SetActive(false);
            DuelManager.instance.operPanel.SetActive(false);
        }
        if (Health <= 0)
            return;
        frameRen.material = GameManager.instance.outLineMat1;
        DuelManager.selectMonster = this;
        DuelManager.instance.homePanel.SetActive(false);
        DuelManager.instance.operPanel.SetActive(true);
        DuelManager.instance.operPanel.GetComponent<RectTransform>().position = new Vector2(Input.mousePosition.x + 10, Input.mousePosition.y);
    }
    public Collider2D Coll()
    {
        return col;
    }
    public void SetInter(bool canUse)//变更交互状态
    {
        interact = canUse;
        InterVisual(canUse);
    }
    private void InterVisual(bool canUse)
    {
        if (My.MyAI && Level != -2)//若为AI回合且不是炸弹
        {
            spriteRenderer.color = Color.white;
            return;
        }
        if (!canUse)//如果不可交互且为玩家回合
        {
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }
    public void CheckHitBack()
    {
        //if (Health <= 0)
        //    return;
        if (HitBaCount < 1)
            return;
        if (sourceMon.Level <= 0 || Level <= 0)
            return;
        if ((Mathf.Abs(sourceMon.posX - posX) + Mathf.Abs(sourceMon.posY - posY)) != 1)
            return;

        //延迟触发无参的HitBack
        seq = DOTween.Sequence();
        seq.InsertCallback(0.3f, HitBack1);
    }
    public void HitBack1()
    {
        Vector3 origPos = transform.position;
        seq.Append(transform.DOMove(sourceMon.transform.position, 0.2f));//撞击动画
        seq.Append(transform.DOMove(origPos, 0.4f));//退回动画
        sourceMon.SetHP(this, -RealAtk);
        HitBaCount -= HBCost;
    }
    public virtual List<Skill> GetSkills()
    {
        List<Skill> sks = skills;
        if (equip.Item != Item.Null)
        { sks = GameManager.itemDic[equip.Item].SkillsForm(sks); }
        return sks;
    }
    public virtual void SetHP(BattleMonster source, int del, Skill skill = Skill.Null)
    {
        //修改动画变量
        sourceMon = source;
        delta = del;
        sourceSkill = skill;
        //延迟触发无参的SetHP1
        seq = DOTween.Sequence();//使用前先更新一下不然无法Interval
        seq.InsertCallback(0.2f, SetHP1);
    }
    public virtual void SetHP1()//由于需要被重写所以不能写成private
    {
        int value = health + delta;
        int pastHealth = health;
        foreach (var bmSt in bmSts)
        {
            value = GameManager.stateDic[bmSt.State].HealthEff(health, value);
        }
        health = value;
        if (health > MaxHP)//加血不能超出血上限
        {
            health = MaxHP;
        }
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
            if (sourceMon != null)
            { sourceMon.damEffect(sourceMon, this, realDel); }//调用sourceMon改变别人HP时的函数
            setHPEffect(sourceMon, this, realDel);//调用HP改变时的函数
            DuelManager.Display2(text, color, transform.position);
        }
        SetHpText();
        if (health <= 0)
        {
            seq = DOTween.Sequence();
            seq.InsertCallback(0.3f, Dead);
        }
        else if (sourceSkill == Skill.Attack)//反击
        {
            CheckHitBack();
        }
    }
    public virtual void SetHPTo(BattleMonster source, int toValue, Skill skill = Skill.Null)//强制将生命值设为某个量
    {
        //修改动画变量
        sourceMon = source;
        endValue = toValue;
        sourceSkill = skill;
        //延迟触发无参的SetHP1
        seq = DOTween.Sequence();//使用前先更新一下不然无法Interval
        seq.InsertCallback(0.2f, SetHPTo1);
    }
    public virtual void SetHPTo1()
    {
        int pastHealth = health;
        health = endValue;
        if (health > MaxHP)//加血不能超出血上限
        {
            health = MaxHP;
        }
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
            if (sourceMon != null)
            { sourceMon.damEffect(sourceMon, this, realDel); }//调用sourceMon改变别人HP时的函数
            setHPEffect(sourceMon, this, realDel);//调用HP改变时的函数
            DuelManager.Display2(text, color, transform.position);
        }
        SetHpText();
        if (health <= 0)
        {
            seq = DOTween.Sequence();
            seq.InsertCallback(0.3f, Dead);
        }
    }
    public virtual void Dead()
    {
        DuelManager.PlayFAnim(GameManager.instance.deadAnimPref, transform.position);
        SoundManager.PlaySE(SoundManager.instance.perishSE);
        string s1;
        if (My.ident == Identity.Duelist)
        {
            s1 = MyMonster ? "我方".Trans() : "对方".Trans();
        }
        else
        {
            if (ownerPos==1)
            { s1 = "玩家1".Trans(); }
            else
            { s1 = "玩家2".Trans(); }
        }
        DuelManager.AddLogText(string.Format("破坏模板A".Trans(), s1,Name));
        DuelManager.battleMonsters.Remove(this);
        if(DuelManager.gridAr[posX, posY].existMonster==false)
        { NetManager.AddPrint(Name + posX + posY + "notExist"); }
        DuelManager.gridAr[posX, posY].existMonster = false;
        if (sourceMon != null)
        { sourceMon.killEffect(sourceMon, this); }//sourceMon击杀时的函数
        deadEffect(sourceMon, this);//死亡回调
        if (MonsterData.deSkill != AutoEffect.Null)//如果AutoEffect不为Null则提示亡语
        { DuelManager.instance.ActMark(this, Skill.DeSki, "亡语"); }
        GameManager.autoEffDic[MonsterData.deSkill].Effect(this);//亡语
        Destroy(gameObject);
        //结算能量
        int ener = DuelManager.DieEner(monsterData);
        int cash = DuelManager.DieCash(monsterData);
        if (MyMonster)//如果死的是我方怪兽
        {
            DuelManager.OppEnergy += ener;
            DuelManager.OppCash += cash;
            DuelManager.PerishCount++;
        }
        else//如果死的是敌方怪兽
        {
            DuelManager.MyEnergy += ener;
            DuelManager.MyCash += cash;
            DuelManager.KillCount++;
        }
    }
    public virtual void Dead2(bool dropCash=true)//无特效版本
    {
        string s1;
        if (My.ident == Identity.Duelist)
        {
            s1 = MyMonster ? "我方".Trans() : "对方".Trans();
        }
        else
        {
            if (ownerPos == 1)
            { s1 = "玩家1".Trans(); }
            else
            { s1 = "玩家2".Trans(); }
        }
        DuelManager.AddLogText(string.Format("破坏模板A".Trans(), s1, Name));
        DuelManager.battleMonsters.Remove(this);
        DuelManager.gridAr[posX, posY].existMonster = false;
        if (sourceMon != null)
        { sourceMon.killEffect(sourceMon, this); }//sourceMon击杀时的函数
        deadEffect(sourceMon, this);//死亡回调
        if (MonsterData.deSkill != AutoEffect.Null)//如果AutoEffect不为Null则提示亡语
        { DuelManager.instance.ActMark(this, Skill.DeSki, "亡语"); }
        GameManager.autoEffDic[MonsterData.deSkill].Effect(this);//亡语
        Destroy(gameObject);
        //结算能量
        int ener = DuelManager.DieEner(monsterData);
        int cash = DuelManager.DieCash(monsterData);
        if (!dropCash)
        {
            cash = 0;
        }
        if (MyMonster)//如果死的是我方怪兽
        {
            DuelManager.OppEnergy += ener;
            DuelManager.OppCash += cash;
            DuelManager.PerishCount++;
        }
        else//如果死的是敌方怪兽
        {
            DuelManager.MyEnergy += ener;
            DuelManager.MyCash += cash;
            DuelManager.KillCount++;
        }
    }
    public virtual void AddState(State state, int count)//施加状态
    {
        if (state == State.Null || count <= 0)
        {
            NetManager.AddPrint("AddState fail");
            return;
        }
        if (ContainState(State.Pure))//若数组有净化状态则return
        { return; }
        foreach (var bmSt in bmSts)//若数组里有与想赋值元素相同的元素，则更新该元素的staCount
        {
            if (bmSt.State == state)
            {
                bmSt.Count = count;
                return;
            }
        }
        foreach (var bmSt in bmSts)//如果数组里有NULL元素，则赋值NULL元素
        {
            if (bmSt.State == State.Null)
            {
                bmSt.State = state;
                bmSt.Count = count;
                return;
            }
        }
    }
    public virtual void TurnState()//回合切换时所有状态的持续时间减少
    {
        foreach (var bmSt in bmSts)
        {
            bmSt.Count -= 0.5f;
        }
    }
    public virtual void ClearState()//清除所有状态
    {
        foreach (var bmSt in bmSts)
        {
            bmSt.State = State.Null;
        }
        ClearStateAnim();
    }
    public int CalculState()//返回当前不为NULL的State数量
    {
        if (bmSts == null)
            return 0;
        int amount = 0;
        foreach (var bmSt in bmSts)
        {
            if (bmSt.State != State.Null)
            { amount++; }
        }
        return amount;
    }
    public bool ContainState(State state)//判断是否含有某状态
    {
        if(bmSts==null)
            return false;
        foreach (var bmSt in bmSts)
        {
            if (bmSt.State == state)
                return true;
        }
        return false;
    }
    public float RemState(State state)//判断某状态的剩余回合
    {
        if (bmSts == null)
            return 0;
        foreach (var bmSt in bmSts)
        {
            if (bmSt.State == state)
                return bmSt.Count;
        }
        return 0;
    }
    public bool CanAddState(State state)//判断某状态是否加得进去
    {
        if (Level < 0 && state != State.Secure)//基地不能添加Secure以外的状态
            return false;
        if (CalculState() >= stateCapa && !ContainState(state))//即无法加入新的状态，也无法更新状态回合
            return false;
        else
            return true;
    }
    public static void SetHPMulti(List<BattleMonster> bms, BattleMonster source, int delta)//有可能造成平局时使用
    {
        for (int i = bms.Count - 1; i >= 0; i--)
        {
            if (i > bms.Count - 1)
                continue;
            if (bms[i].Level == -1)//基地
            {
                int pastHP = bms[i].health;
                bms[i].health += delta;
                int realDel = bms[i].health - pastHP;
                bms[i].SetHpText();
                if (bms[i].MyMonster)
                {
                    if (bms[i].health <= DuelConfig.unlockHP)//基地生命值小于临界值
                    {
                        foreach (var camp in DuelManager.MyCamps)
                        {
                            if (camp.monsterData.level == 3)
                            {
                                camp.lockSpr.gameObject.SetActive(false);
                            }
                        }
                    }
                }
                else
                {
                    if (bms[i].health <= DuelConfig.unlockHP)
                    {
                        foreach (var camp in DuelManager.OppCamps)
                        {
                            if (camp.monsterData.level == 3)
                            {
                                camp.lockSpr.gameObject.SetActive(false);
                            }
                        }
                    }
                }
                if (realDel != 0)
                {
                    Color color = Color.black;
                    string text = "0";
                    if (realDel < 0)
                    {
                        color = Color.red;
                        text = realDel.ToString();
                    }
                    else if (realDel > 0)
                    {
                        color = Color.green;
                        text = "+" + realDel.ToString();
                    }
                    DuelManager.Display2(text, color, bms[i].transform.position);
                }
                if (realDel < 0 && DuelManager.bomb!=null)//基地受伤时，炸弹重新沉睡
                {
                    if (DuelManager.bomb.sleeping)
                    { DuelManager.bomb.StateCount = Bomb.sleepTurn; }
                    else
                    { DuelManager.bomb.Sleep(); }
                }
            }
            else
            {
                bms[i].SetHP(source, delta);
            }
        }
        if (DuelManager.MyHome.Health <= 0 && DuelManager.OppHome.Health <= 0)
        {
            DuelManager.MyHome.Dead();
            DuelManager.OppHome.Dead();
            DuelManager.GameOver(0);
        }
        else if (DuelManager.MyHome.Health <= 0)
        {
            DuelManager.MyHome.Dead();
            DuelManager.GameOver(-1);
        }
        else if (DuelManager.OppHome.Health <= 0)
        {
            DuelManager.OppHome.Dead();
            DuelManager.GameOver(1);
        }
    }
    public void SetHpText()
    {
        hpText.text = string.Format("{0}<color=white>/</color>{1}", Health, MaxHP);
    }
    public void SyncHP(int hp)
    {
        health = hp;
        SetHpText();
    }
    public void DamageAnim()
    {
        transform.DOPunchPosition(new Vector2(0.1f, 0.1f), 0.5f, 4);
    }
    public void RecovAnim(int del)
    {
        if (del <= 0)
            return;
        if (del < 3)
        { DuelManager.PlayFAnim(GameManager.instance.recovAnimPref, transform.position); }
        else
        { DuelManager.PlayFAnim(GameManager.instance.recovAnimPref2, transform.position); }
    }
    public void ClearStateAnim()
    {
        DuelManager.PlayFAnim(GameManager.instance.clearAnimPref, transform.position);
    }
    public bool CanAttack()//用于AI判断是否能正常攻击
    {
        bool bo = true;
        foreach (var st in bmSts)
        {
            if (GameManager.stateDic[st.State].offAttack)
            {
                bo = false;
                break;
            }
        }
        if (RealAtk <= 0)
        { bo = false; }
        return bo;
    }
    public bool CanMove()
    {
        bool bo = true;
        foreach (var st in bmSts)
        {
            if (GameManager.stateDic[st.State].offMove)
            {
                bo = false;
                break;
            }
        }
        if (RealSpeed<=0)
        { bo = false; }
        return bo;
    }
    public bool CanSkill()
    {
        bool bo = true;
        foreach (var st in bmSts)
        {
            if (GameManager.stateDic[st.State].offSkill)
            {
                bo = false;
                break;
            }
        }
        if(GetSkills().Count<=0)
        { bo = false; }
        return bo;
    }

    public virtual void damEffect(BattleMonster bm, BattleMonster target, int delta)//造成伤害或回血回调
    {
        if (equip.Item != Item.Null)
        {
            GameManager.itemDic[equip.Item].damEffect(bm, target, delta);
        }
    }
    public virtual void skillEffect(BattleMonster bm, BattleMonster target, Skill skill)//使用技能（移动）回调
    {
        if (equip.Item != Item.Null)
        {
            GameManager.itemDic[equip.Item].skillEffect(bm, target, skill);
        }
    }
    public virtual void setHPEffect(BattleMonster source, BattleMonster bm, int delta)//受伤或回血回调
    {
        if (equip.Item != Item.Null)
        {
            GameManager.itemDic[equip.Item].setHPEffect(source, bm, delta);
        }
    }
    public virtual State stateEffect(State state)//状态改变回调
    {
        State st = state;
        if (equip.Item != Item.Null)
        {
            st = GameManager.itemDic[equip.Item].stateEffect(this, st);
        }
        return st;
    }
    public virtual void killEffect(BattleMonster bm, BattleMonster target)//击杀回调
    {
        if (equip.Item != Item.Null)
        {
            GameManager.itemDic[equip.Item].killEffect(bm, target);
        }
    }
    public virtual void deadEffect(BattleMonster source, BattleMonster bm)//死亡回调
    {
        if (equip.Item != Item.Null)
        {
            GameManager.itemDic[equip.Item].deadEffect(source, bm);
        }
    }
    public virtual void turnEffect(BattleMonster bm)//每回合回调
    {
        if (equip.Item != Item.Null)
        {
            GameManager.itemDic[equip.Item].turnEffect(bm);
        }
    }
}
