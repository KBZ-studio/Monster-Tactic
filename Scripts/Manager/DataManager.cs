using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class My
{
    public static string name = "p";//本端口的游戏名
    public static string roomName = "room";//所在房间名
    public static ulong id = 0;//steam的用户ID
    private static PlayState state = PlayState.Idle;
    public static PlayState State
    {
        get { return state; }
        set
        {
            PlayState oldState = state;
            state = value;
            if (oldState != state)
            {
                MsgState msgState = new MsgState { state = value };
                msgState.password = WConfig.password;
                GameManager.SendMsg(msgState);
            }
        }
    }
    public static string OppName
    {
        get
        {
            return GameManager.SearchPlayer(oppID).name;
        }
    }//决斗对手游戏名
    public static ulong oppID = 0;
    public static ulong actorID1 = 0;//旁观对象ID
    public static ulong actorID2 = 0;//旁观对象的对手ID
    public static Group group1;//1号位的group
    public static Group group2;//2号位的group
    public static Group selGroup = Group.NoGroup;//预选group
    public static HomeSkill homeSki1;//1号位的基地技能
    public static HomeSkill homeSki2;
    public static HomeSkill selHS = HomeSkill.Null;
    public static string asName1;//1号位的外援
    public static string asName2;
    public static string selAsName;
    public static Group MyGroup
    {
        get
        {
            if (ident == Identity.Null)
            { return selGroup; }
            else if (pos == 1)
            { return group1; }
            else
            { return group2; }
        }
        set
        {
            if (ident == Identity.Null)
            { selGroup = value; }
            else if (pos == 1)
            { group1 = value; }
            else
            { group2 = value; }
        }
    }
    public static Group OppGroup
    {
        get
        {
            if (pos == 1)
            { return group2; }
            else
            { return group1; }
        }
        set
        {
            if (pos == 1)
            { group2 = value; }
            else
            { group1 = value; }
        }
    }
    public static HomeSkill MyHomeSki
    {
        get
        {
            if (ident == Identity.Null)
            { return selHS; }
            else if (pos == 1)
            { return homeSki1; }
            else
            { return homeSki2; }
        }
        set
        {
            if (ident == Identity.Null)
            { selHS = value; }
            else if (pos == 1)
            { homeSki1 = value; }
            else
            { homeSki2 = value; }
        }
    }
    public static HomeSkill OppHomeSki
    {
        get
        {
            if (pos == 1)
            { return homeSki2; }
            else
            { return homeSki1; }
        }
        set
        {
            if (pos == 1)
            { homeSki2 = value; }
            else
            { homeSki1 = value; }
        }
    }
    public static string MyAsName
    {
        get
        {
            if (ident == Identity.Null)
            { return selAsName; }
            else if (pos == 1)
            { return asName1; }
            else
            { return asName2; }
        }
        set
        {

            if (ident == Identity.Null)
            { selAsName = value; }
            else if (pos == 1)
            { asName1 = value; }
            else
            { asName2 = value; }
        }
    }
    public static string OppAsName
    {
        get
        {
            if (pos == 1)
            { return asName2; }
            else
            { return asName1; }
        }
        set
        {
            if (pos == 1)
            { asName2 = value; }
            else
            { asName1 = value; }
        }
    }
    public static Identity ident = Identity.Null;
    public static DuelMode duelMode = DuelMode.Null;
    public static int pos;//决斗时的位置
    public static int OppPos
    {
        get
        {
            if (oppID == 0)
            { return 0; }
            return pos == 1 ? 2 : 1;
        }
    }
    public static int at1Pos;//旁观对象Pos
    public static int at2Pos
    {
        get
        {
            if (actorID1 == 0)
            { return 0; }
            return at1Pos == 1 ? 2 : 1;
        }
    }
    public static int firstPosition;//先攻位
    public static bool newSpect = false;//是否有新的旁观者
    public static int oppScore;//休闲模式是休闲分，排位模式是排位分
    private static int score;
    public static int Score
    {
        get { return score; }
        set
        {
            score = value;
            if (score > 9999)
            { score = 9999; }
        }
    }
    public static int winTime;
    public static int loseTime; 
    private static int winStreak;//连胜
    public static int WinStreak
    {
        get
        {
            return winStreak;
        }
        set
        {
            winStreak = value;
            if(winStreak>winStreakM)//如果当前连胜数破记录
            { winStreakM = winStreak; }
        }
    }
    public static int winStreakM;//最大连胜
    public static bool pos1AI;
    public static bool pos2AI;
    public static bool MyAI//我方是否使用AI
    {
        get
        {
            if (pos == 1)
            { return pos1AI; }
            else
            { return pos2AI; }
        }
        set
        {
            if (pos == 1)
            { pos1AI = value; }
            else
            { pos2AI = value; }
        }
    }
    public static bool OppAI//对手是否使用AI
    {
        get
        {
            if (My.pos == 1)
            { return pos2AI; }
            else
            { return pos1AI; }
        }
        set
        {
            if (My.pos == 1)
            { pos2AI = value; }
            else
            { pos1AI = value; }
        }
    }
}
[Serializable]
public class Player
{
    public string name = "player";
    public PlayState state = PlayState.Idle;
    public ulong id;
    public int score;//休闲模式是休闲分，排位模式是排位分
    public int winStreak;//休闲模式是休闲连胜，排位模式是排位连胜
    public int turnTime = 50;
    public int startEnergy = 5;//开局时的初始能量
    public int startCash = 5;//开局时的金钱
    public int exHomeHP = 5;//附加基地血量
    public string password = "";//密码
}
public static class GameConfig
{
    public static bool bloMyNa = false;//是否遮挡自己的名字
    public static bool bloOthNa = false;//是否遮挡别人的名字
    public static bool bloRmNa = false;//是否遮挡房间的名字
}
public static class DuelConfig
{
    public static int costFact = 1;//技能所消耗能量的倍率
    public static int popul = 4;//人口上限
    public static int exHomeHP = 10;//附加基地血量
    public static int startEnergy = 5;//开局时的初始能量
    public static int startCash = 9;//开局时的金钱
    public static int turnEnergy = 1;//每轮自动增长的能量
    public static int sumHPL1 = 2;//召唤1级兵消耗的基地生命
    public static int unlockHP = 15;//解锁三级怪的基地血量
    public static int turnTime = 50;
    public static int maxExTime = 120;
    public static int maxMoveCount = 10;//每回合所有怪兽的总的移动次数限制
    public static int maxActCount = 10;//每回合所有怪兽的总的行动次数限制
    public static int maxSumCount = 1;//每回合召唤怪兽次数限制
    public static int maxBuyCount = 1;//每回合购买次数限制
    public static int maxRefCount = 1;//每回合刷新次数限制
    public static int maxUseCount = 1;//每回合使用次数限制
    public static int maxInventItem = 3;//仓库容量
    public static int maxShopItem = 3;//商店容量
    public static bool useBomb = true;
}
public enum HostAct//房主操作
{
    NoAct,
    Kick,//踢出
    Refuse,//拒绝连接
}
public enum PlayState//玩家状态
{
    Idle,//空闲
    Wait,//待战
    Duel,//正在对战
    LookBy,//旁观
    Loading,//载入
}
public enum Identity//玩家进入的是哪种模式
{
    Null,
    Duelist,//联网对战
    Reconn,//断线重连
    Spectator,//旁观者
    Pract,//同屏对战
    PVE,//单机模式
    RePlay,//回放
    Endless,
}
public enum DuelMode//哪种形式的联网对战
{
    Null,
    Room,
    Casual,//休闲匹配
    Rank,//排位匹配
}
public enum Group
{
    NoGroup,
    SP,
    Free,
    Fusion,
    Human,
    Ghost,
    Wilds,
    Alchemy
}
public enum GroupType
{
    Normal,
    Unusable,
    Boss
}
public enum Operation
{
    Null,
    Summon,
    Battle
}
public enum GridState//格子状态
{
    Null,
    MyTrap,
    rivTrap
}
public enum HomeSkill//基地技能
{
    Null,
    Charge,//充能
    Supply,//补给
    Impact,//对攻
    Broadcast,//广播
    Punish,//制裁
}
public enum AutoEffect//被动技能
{
    Null,
    PEner1,//增加我方能量
    PEner2,
    MEner1,//减少我方能量
    MEner2,
    PREner1,//增加敌方能量
    PREner2,
    MREner1,//减少敌方能量
    MREner2,
    MMyHome1,//扣除我方基地生命
    MRivHome1,//扣除敌方基地生命
    excite,//获得3回合加速状态
    active,//获得3回合强力状态
    hate,//给对方3级怪1点伤害
    devote,//回复我方3级怪1点生命
    fresh,//解除我方所有怪兽状态
    speech,//给我方所有怪兽施加2回合强壮
    enigma,//随机获得一个限定技
    GodEye,//查看对方的基地技能
}
public enum Skill
{
    Null,
    Attack,
    Move,

    HardHit,//重击
    SuperHit,//超重击
    DesHardHit,//绝望重击
    StrikeWeak,//攻击弱点
    Imitate,//模仿攻击
    HuntGiant,//狩猎巨人
    CombHit,//协同攻击
    Demolition,//拆迁
    Judge,//审判
    Sacrifice,//鱼死网破
    Suck,//吸血
    Kill,//即死
    Suppress,//压制

    MoreMove,//额外移动
    FriendTransf,//心灵传送
    HateTransf,//憎恨传送
    Teleport,//瞬移

    DashAttack,//突进攻击
    LineAttack,//线性攻击
    Stab,//穿刺
    AhrimanLaser,//欧利曼轰天炮
    Cross,//十字攻击
    CircleSlash,//环击
    CircleCombat,//高维环击
    Explode,//自爆

    Shoot,//射击
    Snipe,//狙击
    DesShoot,//绝望射击
    MagicArrow,//任意箭
    GetArrow,//远射准备
    Implosion,//雷鸣爆弹
    RuinCity,//灭城星
    Cannon,//火炎炮弹
    DeathInform,//死亡宣告
    MassDistortion,//重力反噬
    FireRain,//火雨
    Armageddon,//世界末日
    DoomShine,//毁灭之光

    Cure,//治疗
    Regenerate,//再生
    Reborn,//重生
    Cheer,//重整旗鼓

    Dispel,//驱散
    Clear,//净化
    Purify,//纯净光环
    Barrier,//屏障
    DisSkill,//封魔
    DisMove,//断足
    DisAttack,//缴械
    DazeAttack,//眩晕攻击
    CripAttack,//断足攻击
    ShockAttack,//休克攻击
    Empoison,//下毒
    Entangle,//深渊缠绕
    HighSpeed,//加速
    Hasten,//援助加速
    Strong,//强壮
    Train,//加强
    Defend,//防御
    Protect,//援助护盾
    Unbodied,//虚化
    Secure,//守护
    ShockSpell,//休克魔咒

    Tempt,//诱惑
    Attract,//引力
    Repulsion,//斥力

    Contribute,//能源贡献
    Absorb,//吸收
    Steal,//盗窃
    ArcaneAbsorb,//灵子吸收

    Fusion,//融合
    EvocateI,//招魂术I
    EvocateII,//招魂术II
    EvocateIII,//招魂术II
    DoomRitual,//末日降临式

    SwallowTime,//吞噬时间

    OHardHit,
    OMoreMove,
    OShoot,
    OMagicArrow,
    OFusion,


    //这些额外的枚举必须加在最后面
    DeSki,//亡语
    BornSki,//战吼
    HomeSki,//基地技能
    OtherSki,//未来的其他类型的技能
}
public enum State//怪物状态
{
    Null,
    NoAttack,
    NoSkill,
    NoMove,
    SpeedUp,//加速
    DamageUp,//强壮
    Phantom,//虚化
    Barrier,//屏障
    Pure,//无法被施加任何状态
    Detention,//束缚
    Daze,//眩晕
    Slow,//迟缓
    Sick,//疾病
    Toxic,//中毒
    Anger,//愤怒。无法使用技能，攻击力+1
    Shock,
    Armour,//伤害-1
    Secure,//基地不受伤害
}
public enum Item//道具
{
    Null,
    PotionS,
    PotionM,
    PotionL,
    PotionRe,
    WindScroll,
    Sword,//剑
    Boot,//鞋
    HeavyArmor,//重甲
    LightArmor,//轻甲
    CurseBlade,//诅咒之剑
    Shield,//圆盾
    Bow,//弓
    Hammer,//锤
    MagicStaff,//魔力法杖
    FusionBook,//融合秘本
    PureAmulet,//纯净护身符
    FirmSword,//不屈之刃
    SuckDagger,//吸血匕首
    GhoulBlade,//食尸剑
    EnegyGear,//能量提取器
    NecroStaff,//唤灵杖
    KingLance,//帝王枪

    TopPotion,//极限血瓶
    VitalArmor,//活力轻甲
    PlateArmor,//板甲
    HolySword,//圣剑
    HolyShield,//圣盾
    MagicShield,//魔法盾
    BlessAmulet,//恩惠护符
    ThundStaff,//雷鸣权杖
    HeroSword,//英雄剑
    VampBlade,//吸血鬼刃
    EnergyBoot,//蓄能鞋
    DeathBlade,//猛鬼剑
    GreatBow,//卓越之弩
    AresBook,//战神之书
}
public enum Tutorial
{
    Null,
    UI,
    Sommon,
    Battle,
    Home,
    Item,
}
[Serializable]
public struct Coord
{
    public int posX;
    public int posY;
}
[Serializable]
public struct HSSprite
{
    public HomeSkill hs;
    public Sprite sprite;
}
[Serializable]
public struct ItemSpr
{
    public Sprite spr;//有背景的图
    public Sprite sprU;//透明背景图
}
[Serializable]
public struct GroupBGM
{
    public Group group;
    public AudioClip bgmClip;
}
[Serializable]
public struct DChat//决斗过程中的快捷聊天
{
    public KeyCode kc;
    public int order;
    public string text;
}
