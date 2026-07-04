using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Home : BattleMonster
{
    public static int posX1=0;//1号位基地的X
    public static int posX2=8;//2号位基地的X
    public static int posY1=4;
    public static int posY2=4;
    public override MonsterData MonsterData
    {
        get { return monsterData; }
        set
        {
            monsterData = value;
            col = transform.GetComponent<Collider2D>();
            spriteRenderer = transform.Find("sprite").GetComponent<SpriteRenderer>();
            frameRen = transform.Find("Frame").GetComponent<SpriteRenderer>();
            hpText = transform.Find("HP").GetComponent<TextMesh>();
            spriteRenderer.sprite = monsterData.sprite;

            MaxHP = monsterData.health;
            health = MaxHP;
            SetHpText();
        }
    }
    public override int Health
    {
        get { return health; }
    }
    private void Start()
    {
        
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
        }
        frameRen.material = GameManager.instance.outLineMat1;
        DuelManager.selectMonster = this;
        DuelManager.instance.operPanel.SetActive(false);
        DuelManager.instance.homePanel.SetActive(true);
        DuelManager.instance.homePanel.GetComponent<RectTransform>().position = new Vector2(Input.mousePosition.x + 10, Input.mousePosition.y);
        if(HomeSkiBtn.instance!=null)
        {
            if (My.MyHomeSki == HomeSkill.Null)
            {
                HomeSkiBtn.instance.gameObject.SetActive(false);
            }
            else
            {
                HomeSkiBtn.instance.gameObject.SetActive(true);
            }
        }
    }
    private void OnMouseEnter()
    {
        if (EventSystem.current.IsPointerOverGameObject())//防止穿透UI
            return;
        if (DuelManager.summonMonObj != null)
            return;
        //是否显示提示箭头
        if (DuelManager.skill == Skill.Null && DuelManager.homeSkill == HomeSkill.Null)
        {
            if (MyMonster && DuelManager.MyTurn && interact)
            { DuelManager.instance.arrow.transform.position = transform.position; }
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
        string itemStr = "";
        string homeSkiStr = "";
        string stateStr = "";
        string shopStr = "";
        string rpStr = "";//只在回放里用
        if(CalculState() > 0)
        {
            stateStr = "状态".Trans()+"：";
            foreach (var bmSt in bmSts)
            {
                if (bmSt.State == State.Null)
                    continue;
                stateStr += string.Format("{0}:{1}。", GameManager.stateDic[bmSt.State].name.Trans(), bmSt.Count);
            }
        }
        if (MyMonster)
        {
            if(DuelManager.MyStocks.Count>0)
            {
                itemStr = "仓库物品".Trans()+"：";
                for (int i = 0; i < DuelManager.MyStocks.Count; i++)
                {
                    itemStr += string.Format("[{0}]", GameManager.itemDic[DuelManager.MyStocks[i]].Name);
                    if (i < DuelManager.MyStocks.Count - 1)
                    { itemStr += "、"; }
                    else if (i == DuelManager.MyStocks.Count - 1)
                    { itemStr += "。"; }
                }
            }
            if (My.MyHomeSki != HomeSkill.Null)
            {
                homeSkiStr = "技能未使用。".Trans();
            }
            else
            {
                homeSkiStr = "已使用技能。".Trans();
            }
        }
        else
        {
            if(DuelManager.OppStocks.Count > 0)
            {
                itemStr = "仓库物品".Trans()+"：";
                for (int i = 0; i < DuelManager.OppStocks.Count; i++)
                {
                    itemStr += string.Format("[{0}]", GameManager.itemDic[DuelManager.OppStocks[i]].Name);
                    if (i < DuelManager.OppStocks.Count - 1)
                    { itemStr += "、"; }
                    else if (i == DuelManager.OppStocks.Count - 1)
                    { itemStr += "。"; }
                }
            }
            if (My.OppHomeSki != HomeSkill.Null)
            {
                homeSkiStr = "技能未使用。".Trans();
            }
            else
            {
                homeSkiStr = "已使用技能。".Trans();
            }
        }
        if (My.ident==Identity.RePlay)
        {
            homeSkiStr = "";
            //判断这个基地是几号位。然后显示对应的外援、基地技、商店
            if(ownerPos==1)
            {
                if(My.asName1!="")
                { rpStr += "外援".Trans()+"：" + My.asName1.Trans()+"."; }
                if (My.homeSki1 != HomeSkill.Null)
                { rpStr += "基地技能".Trans() + "：" + GameManager.homeSkiDic[My.homeSki1].name.Trans() + "."; }
                rpStr += "商店物品".Trans() + "：";
                for (int i = 0; i < DuelManager.shopItems1.Count; i++)
                {
                    rpStr += string.Format("[{0}]", GameManager.itemDic[DuelManager.shopItems1[i]].Name);
                    if(i< DuelManager.shopItems1.Count-1)
                    { rpStr +="、";}
                    else if (i == DuelManager.shopItems1.Count - 1)
                    { rpStr += "。"; }
                }
            }
            else
            {
                if (My.asName2 != "")
                { rpStr += "外援".Trans() + "：" + My.asName2.Trans() + "."; }
                if (My.homeSki2 != HomeSkill.Null)
                { rpStr += "基地技能".Trans() + "：" + GameManager.homeSkiDic[My.homeSki2].name.Trans() + "."; }
                rpStr += "商店物品".Trans() + "：";
                for (int i = 0; i < DuelManager.shopItems2.Count; i++)
                {
                    rpStr += string.Format("[{0}]", GameManager.itemDic[DuelManager.shopItems2[i]].Name);
                    if (i < DuelManager.shopItems2.Count - 1)
                    { rpStr += "、"; }
                    else if (i == DuelManager.shopItems2.Count - 1)
                    { rpStr += "."; }
                }
            }
        }
        else if (My.ident == Identity.Duelist && MyMonster)
        {
            shopStr = "商店物品".Trans() + "：";
            for (int i = 0; i < DuelManager.MyShopItems.Count; i++)
            {
                shopStr += string.Format("[{0}]", GameManager.itemDic[DuelManager.MyShopItems[i]].Name);
                if (i < DuelManager.MyShopItems.Count - 1)
                { shopStr += "、"; }
                else if (i == DuelManager.MyShopItems.Count - 1)
                { shopStr += "。"; }
            }
        }
        string s = homeSkiStr + itemStr + stateStr + shopStr + rpStr;
        DuelManager.SetInfoText(s);
    }
    public override void SetHP1()
    {
        if
            (
            sourceMon != null &&
            ContainState(State.Secure) &&
            delta < 0 &&
            sourceMon.Level > 0 &&
            DuelManager.CheckMonCount(MyMonster) > 0
            )//若有守护状态且我方有怪兽，则屏蔽对方怪兽的伤害
        {
            if ((sourceMon.MyMonster != MyMonster))//如果造成伤害的怪兽与该Home不同边
            {
                delta = 0;
            }
        }
        int value = health + delta;
        int pastHealth = health;
        health = value;
        if (health > MaxHP)//加血不能超出血上限
        {
            health = MaxHP;
        }
        int realDel = health - pastHealth;
        SetHpText();
        if (MyMonster)//我方基地受伤害
        {
            if (health <= DuelConfig.unlockHP)
            {
                foreach (var camp in DuelManager.MyCamps)//解锁3级怪
                {
                    if (camp.monsterData.level == 3)
                    {
                        camp.lockSpr.gameObject.SetActive(false);
                    }
                }
                if(health<=0)//基地破坏，决定胜负
                {
                    seq = DOTween.Sequence();
                    seq.InsertCallback(0.3f, Dead);
                    DuelManager.GameOver(-1); 
                }
            }
        }
        else//敌方基地受伤害
        {
            if (health <= DuelConfig.unlockHP)
            {
                foreach (var camp in DuelManager.OppCamps)
                {
                    if (camp.monsterData.level == 3)
                    {
                        camp.lockSpr.gameObject.SetActive(false);
                    }
                }
                if (health <= 0)
                {
                    seq = DOTween.Sequence();
                    seq.InsertCallback(0.3f, Dead);
                    DuelManager.GameOver(1); 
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
        if(realDel<0&&DuelManager.bomb!=null)
        {
            if(DuelManager.bomb.sleeping)
            { DuelManager.bomb.StateCount = Bomb.sleepTurn; }
            else
            { DuelManager.bomb.Sleep(); }
        }
    }
    public override void SetHPTo1()
    {
        int pastHealth = health;
        health = endValue;
        if (health > MaxHP)//加血不能超出血上限
        {
            health = MaxHP;
        }
        int realDel = health - pastHealth;
        SetHpText();
        if (MyMonster)//我方基地受伤害
        {
            if (health <= DuelConfig.unlockHP)
            {
                foreach (var camp in DuelManager.MyCamps)//解锁3级怪
                {
                    if (camp.monsterData.level == 3)
                    {
                        camp.lockSpr.gameObject.SetActive(false);
                    }
                }
                if (health <= 0)//基地破坏，决定胜负
                {
                    seq = DOTween.Sequence();
                    seq.InsertCallback(0.3f, Dead);
                    DuelManager.GameOver(-1);
                }
            }
        }
        else//敌方基地受伤害
        {
            if (health <= DuelConfig.unlockHP)
            {
                foreach (var camp in DuelManager.OppCamps)
                {
                    if (camp.monsterData.level == 3)
                    {
                        camp.lockSpr.gameObject.SetActive(false);
                    }
                }
                if (health <= 0)
                {
                    seq = DOTween.Sequence();
                    seq.InsertCallback(0.3f, Dead);
                    DuelManager.GameOver(1);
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
        if (realDel < 0 && DuelManager.bomb!=null)
        {
            if (DuelManager.bomb.sleeping)
            { DuelManager.bomb.StateCount = Bomb.sleepTurn; }
            else
            { DuelManager.bomb.Sleep(); }
        }
    }
    public override void Dead()
    {
        DuelManager.PlayFAnim(GameManager.instance.deadAnimHPref, transform.position);
        SoundManager.PlaySE(SoundManager.instance.perishSE2);
        DuelManager.battleMonsters.Remove(this);
        DuelManager.gridAr[posX, posY].existMonster = false;
        Destroy(gameObject);
    }
}
