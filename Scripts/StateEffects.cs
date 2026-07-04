using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NullEffect:StateBase
{
    public NullEffect()
    {
        State = State.Null;
    }
}
public class NoAttackEffect : StateBase
{
    public NoAttackEffect()
    {
        State = State.NoAttack;
        name = "封印攻击";
        descrip = "无法普通攻击";
        offAttack = true;
    }
}
public class NoSkillEffect : StateBase
{
    public NoSkillEffect()
    {
        State = State.NoSkill;
        name = "封印技能";
        descrip = "无法使用技能";
        offSkill = true;
    }
}
public class NoMoveEffect : StateBase
{
    public NoMoveEffect()
    {
        State = State.NoMove;
        name = "封印移动";
        descrip = "无法移动";
        offMove = true;
    }
}
public class PhantomEffect : StateBase
{
    public PhantomEffect()
    {
        State = State.Phantom;
        name = "虚化";
        descrip = "不会受到伤害，同时自己的伤害也为0";
    }
    public override int AtkEff(int damage)
    {
        return 0;
    }
    public override int HealthEff(int health,int value)
    {
        return health;
    }
}
public class BarrierEffect : StateBase
{
    public BarrierEffect()
    {
        State = State.Barrier;
        name = "屏障";
        descrip = "受到伤害时，伤害不会超过1";
    }
    public override int HealthEff(int health, int value)
    {
        if (value < health)
        { return health - 1; }//最多只受1点伤害
        else
        { return value; }
    }
}
public class PureEffect : StateBase
{
    public PureEffect()
    {
        State = State.Pure;
        name = "纯净";
        descrip = "虽然没有任何有益效果，但可以防止敌人施加负面状态";
    }
}
public class DetentionEffect : StateBase
{
    public DetentionEffect()
    {
        State = State.Detention;
        name = "束缚";
        descrip = "无法攻击和移动";
        offAttack = true;
        offMove = true;
    }
}
public class DazeEffect : StateBase
{
    public DazeEffect()
    {
        State = State.Daze;
        name = "眩晕";
        descrip = "无法使用攻击和技能";
        offAttack = true;
        offSkill = true;
    }
}
public class SpeedUpEffect : StateBase
{
    public SpeedUpEffect()
    {
        State = State.SpeedUp;
        name = "加速";
        descrip = "速度+1";
    }
    public override int SpeedEff(int speed)
    {
        return speed+1;
    }
}
public class DamageUpEffect : StateBase
{
    public DamageUpEffect()
    {
        State = State.DamageUp;
        name = "强壮";
        descrip = "攻击力+1";
    }
    public override int AtkEff(int damage)
    {
        return damage + 1;
    }
}
public class ArmourEffect : StateBase
{
    public ArmourEffect()
    {
        State = State.Armour;
        name = "防护";
        descrip = "受到的伤害-1";
    }
    public override int HealthEff(int health, int value)
    {
        if (value < health)
        { return value + 1; }//伤害值减1
        else
        { return value; }
    }
}
public class SecureEffect : StateBase
{
    public SecureEffect()
    {
        State = State.Secure;
        name = "守护";
        descrip = "若我方有怪兽，基地不会受到对方怪兽的伤害";
    }
}
public class ShockEffect : StateBase
{
    public ShockEffect()
    {
        State = State.Shock;
        name = "休克";
        descrip = "无法进行任何操作";
        offAttack = true;
        offMove = true;
        offSkill = true;
    }
}
public class ToxicEffect : StateBase
{
    public ToxicEffect()
    {
        State = State.Toxic;
        name = "中毒";
        descrip = "当生命值大于1时，每回合-1";
    }
    public override void TurnEff(BattleMonster bm)
    {
        if(bm.Health>1)
        { bm.SetHP(null, -1); }
    }
}
