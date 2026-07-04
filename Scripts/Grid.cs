using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Grid : MonoBehaviour
{
    public GameObject tile;//方块图
    public SpriteRenderer spr;//本体图片
    public SpriteRenderer stateSpr;//状态图
    public Collider2D col;
    public int xInd;
    public int yInd;
    public bool existMonster = false;
    public bool interact=false;//是否可交互
    private GridState state=GridState.Null;
    public GridState State
    {
        get { return state; }
        set
        {
            state = value;
            //根据State改变stateSpr
        }
    }
    public static float xSpacing = 1.37f;//格子的间距
    public static float ySpacing = 1.05f;
    public static float xStart = -5.5f;//第一个格子的位置
    public static float yStart = -4.2f;

    private void Awake()
    {
        tile = transform.Find("Tile").gameObject;
        tile.GetComponent<GridTile>().grid = this;
        spr = transform.GetComponent<SpriteRenderer>();
        stateSpr = transform.Find("StateSpr").GetComponent<SpriteRenderer>();
        col = transform.GetComponent<BoxCollider2D>();
    }
    private void OnMouseEnter()
    {
        //是否显示提示箭头
        if (!interact)
            return;
        if (DuelManager.skill != Skill.Null)
        {
            if (GameManager.skillDic[DuelManager.skill].useArrow)
            { DuelManager.instance.arrow.transform.position = transform.position; }
        }
        else if (DuelManager.homeSkill != HomeSkill.Null)
        {
            if (GameManager.homeSkiDic[DuelManager.homeSkill].useArrow)
            { DuelManager.instance.arrow.transform.position = transform.position; }
        }
    }
    private void OnMouseExit()
    {
        DuelManager.instance.arrow.transform.position = GameManager.awayScrVec;
    }
    private void OnMouseDown()
    {
        if (!interact)
            return;
        if (DuelManager.summonMonObj != null)
        {
            DuelBehav db = new DuelBehav { behType = BehType.Sum, sumCmName = DuelManager.summonMonData.name, pos = My.pos };
            db.coords.Add(new Coord { posX = xInd, posY = yInd });
            DuelManager.tape.dbTape.Add(db);
            MsgSummon msgSummon = new MsgSummon { bmName = DuelManager.summonMonData.name, IndexX = xInd, IndexY = yInd };
            GameManager.SendMsg(msgSummon);
            Destroy(DuelManager.summonMonObj);
            DuelManager.DisableGrids();
        }
    }
    public Collider2D Coll()
    {
        return col;
    }
    public void Able()//高亮效果
    {
        tile.SetActive(true);
    }
    public void Disable()//取消高亮效果
    {
        tile.SetActive(false);
    }
    public void SetInter(bool canUse)//变更交互状态
    {
        interact = canUse;
        InterVisual(canUse);
    }
    public void InterVisual(bool canUse)//激活和禁用的视觉效果
    {
        if (canUse && !My.MyAI)
        {
            Able();
        }
        else
        {
            Disable();
        }
    }
    public static BattleMonster SummonMonster(MonsterData monsterData, bool isMy, int posX, int posY)
    {
        GameManager.monCollDic[monsterData.name] = true;//在gallery里解锁
        GameObject bmObject = Instantiate(DuelManager.instance.battleMonsterPref);
        SumAnim(posX, posY, bmObject);
        BattleMonster battleMonster = bmObject.GetComponent<BattleMonster>();
        DuelManager.battleMonsters.Add(battleMonster);
        battleMonster.MyMonster = isMy;
        battleMonster.posX = posX;
        battleMonster.posY = posY;
        battleMonster.MonsterData = monsterData;
        battleMonster.SetInter(true);
        DuelManager.gridAr[posX, posY].existMonster = true;
        if (battleMonster.MonsterData.bornSkill != AutoEffect.Null)//若有战吼则提示
        { DuelManager.instance.ActMark(battleMonster, Skill.BornSki, "战吼"); }
        GameManager.autoEffDic[battleMonster.MonsterData.bornSkill].Effect(battleMonster);//战吼
        string log;
        if (My.ident == Identity.Duelist)
        { log = isMy ? string.Format("召唤模板B".Trans(), monsterData.name.Trans()) : string.Format("召唤模板C".Trans(), monsterData.name.Trans()); }
        else
        {
            string s1 ;
            if(battleMonster.ownerPos==1)
            { s1 = "玩家1".Trans(); }
            else
            { s1 = "玩家2".Trans(); }
            log = string.Format("召唤模板A".Trans(), s1, monsterData.name.Trans());
        }
        DuelManager.AddLogText(log);

        SpriteRenderer monSpriteRen = bmObject.transform.Find("sprite").GetComponent<SpriteRenderer>();
        //自动缩放
        float sizeX = 1.1f;
        float sizeY = 1.1f;
        float xSca = sizeX / monSpriteRen.bounds.size.x;
        float ySca = sizeY / monSpriteRen.bounds.size.y;
        monSpriteRen.transform.localScale = new Vector2(xSca, ySca);

        bool isAs = false;//是否是外援

        if (isMy)
        {
            DuelManager.sumCount -= 1;
            if (posX != DuelManager.MyHome.posX)
            { battleMonster.ActCount = 0; }
            else
            { battleMonster.ActCount = 1; }
            battleMonster.MoveCount = 0;//到时候要改成刚召唤的不能移动
            if (monsterData.name == My.MyAsName)
            { isAs = true; }
        }
        else
        {
            if (monsterData.name == My.OppAsName)
            { isAs = true; }
        }

        if (battleMonster.ownerPos == 1)
        { battleMonster.frameRen.color = Color.red; }
        else
        { battleMonster.frameRen.color = Color.blue; }

        if (monsterData.level == 1)
        {
            if (isMy)
            { DuelManager.MyHome.SetHP(battleMonster, -DuelConfig.sumHPL1); }
            else
            { DuelManager.OppHome.SetHP(battleMonster, -DuelConfig.sumHPL1); }
        }
        else if (monsterData.level == 2)
        {
            if (isMy)
            {
                DuelManager.MyEnergy -= monsterData.sumEner + DuelManager.MyMon2Count;
                DuelManager.MyMon2Count++;//下次召唤2级怪的需求增加了
            }
            else
            {
                DuelManager.OppEnergy -= monsterData.sumEner + DuelManager.OppMon2Count;
                DuelManager.OppMon2Count++;//下次召唤2级怪的需求增加了
            }
        }
        else if (monsterData.level == 3)
        {
            if (isMy)
            {
                DuelManager.MyEnergy -= monsterData.sumEner;
                foreach (var camp in DuelManager.MyCamps)
                {
                    if (camp.monsterData == monsterData)
                    {
                        DuelManager.MyCamps.Remove(camp);
                        Destroy(camp.gameObject);
                        break;
                    }
                }
            }
            else
            {
                DuelManager.OppEnergy -= monsterData.sumEner;
                foreach (var camp in DuelManager.OppCamps)
                {
                    if (camp.monsterData == monsterData)
                    {
                        DuelManager.OppCamps.Remove(camp);
                        Destroy(camp.gameObject);
                        break;
                    }
                }
            }
        }
        //召唤外援之后移除外援的Camp
        if (isAs)
        {
            if (isMy)
            {
                foreach (var camp in DuelManager.MyCamps)
                {
                    if (camp.monsterData == monsterData)
                    {
                        DuelManager.MyCamps.Remove(camp);
                        Destroy(camp.gameObject);
                        My.MyAsName = "";
                        break;
                    }
                }
            }
            else
            {
                foreach (var camp in DuelManager.OppCamps)
                {
                    if (camp.monsterData == monsterData)
                    {
                        DuelManager.OppCamps.Remove(camp);
                        Destroy(camp.gameObject);
                        My.OppAsName = "";
                        break;
                    }
                }
            }
        }
        else if(monsterData.level<3)//既不是三级怪又不是外援，则遍历CAMP将图片透明度还原
        {
            if (isMy)
            {
                foreach (var camp in DuelManager.MyCamps)
                {
                    camp.spr.color = new Color(1, 1, 1, 1);
                }
            }
        }
        return battleMonster;
    }
    public static BattleMonster SpecialSummon(MonsterData monsterData, bool isMy, int posX, int posY)
    {
        GameManager.monCollDic[monsterData.name] = true;
        GameObject bmObject = Instantiate(DuelManager.instance.battleMonsterPref);
        SumAnim2(posX, posY, bmObject);
        BattleMonster battleMonster = bmObject.GetComponent<BattleMonster>();
        DuelManager.battleMonsters.Add(battleMonster);
        battleMonster.MyMonster = isMy;
        battleMonster.posX = posX;
        battleMonster.posY = posY;
        battleMonster.MonsterData = monsterData;
        battleMonster.SetInter(true);
        DuelManager.gridAr[posX, posY].existMonster = true;
        if (battleMonster.MonsterData.bornSkill != AutoEffect.Null)//若有战吼则提示
        { DuelManager.instance.ActMark(battleMonster, Skill.BornSki, "战吼"); }
        GameManager.autoEffDic[battleMonster.MonsterData.bornSkill].Effect(battleMonster);//战吼

        SpriteRenderer monSpriteRen = bmObject.transform.Find("sprite").GetComponent<SpriteRenderer>();
        //自动缩放
        float scaleX = bmObject.transform.localScale.x;
        float scaleY = bmObject.transform.localScale.y;
        float sizeX = 1.1f;
        float sizeY = 1.1f;
        float xSca = sizeX / monSpriteRen.bounds.size.x;
        float ySca = sizeY / monSpriteRen.bounds.size.y;
        monSpriteRen.transform.localScale = new Vector2(xSca*scaleX, ySca*scaleY);

        if (isMy)
        {
            battleMonster.ActCount = 1;
            battleMonster.MoveCount = 1;
        }
        else
        {
        }

        if (battleMonster.ownerPos == 1)
        { battleMonster.frameRen.color = Color.red; }
        else
        { battleMonster.frameRen.color = Color.blue; }

        return battleMonster;
    }
    private static void SumAnim(int posX, int posY, GameObject gameObj)
    {
        Vector3 gridPosition = DuelManager.gridAr[posX, posY].BMGrPos();
        Vector3 startPosition = new Vector3(gridPosition.x, gridPosition.y + 10, BattleMonster.posZ);
        gameObj.transform.position = startPosition;
        Sequence seq = DOTween.Sequence();
        seq.Append(gameObj.transform.DOMove(gridPosition, 0.4f));
        SoundManager.PlaySE(SoundManager.instance.summonSE);
    }
    private static void SumAnim2(int posX, int posY, GameObject gameObj)//特殊召唤动画
    {
        Vector3 gridPosition = DuelManager.gridAr[posX, posY].BMGrPos();
        gameObj.transform.position = gridPosition;
        gameObj.transform.localScale = new Vector2(0.2f, 0.2f);
        gameObj.transform.DOScale(new Vector3(1, 1, 1), 1);
        //SoundManager.PlaySE(SoundManager.instance.summonSE2);
    }
    public Vector3 BMGrPos()//得到BM在GR上的坐标
    {
        Vector3 vt = new Vector3(transform.position.x, transform.position.y, BattleMonster.posZ);
        return vt;
    }
}
