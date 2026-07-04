using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bandage : EdItemBase
{
    public Bandage()
    {
        name = "绷带";
        EdItem = EdItem.Bandage;
        price = 10;
        hpBonus = 4;
        sellCount = 2;
    }
    public override void ConsumEffect()
    {
        EndlessManager.hp += hpBonus;
    }
}
public class Battery : EdItemBase
{
    public Battery()
    {
        name = "电池";
        EdItem = EdItem.Battery;
        price = 9;
        enerBonus = 5;
        sellCount = 2;
    }
    public override void ConsumEffect()
    {
        EndlessManager.energy += enerBonus;
    }
}
public class CashPouch : EdItemBase
{
    public CashPouch()
    {
        name = "金钱袋";
        EdItem = EdItem.CashPouch;
        price = 8;
        cashBonus = 9;
        sellCount = 2;
    }
    public override void ConsumEffect()
    {
        EndlessManager.cash += cashBonus;
    }
}
public class TearGas : EdItemBase
{
    public TearGas()
    {
        name = "瓦斯弹";
        EdItem = EdItem.TearGas;
        price = 11;
        sellCount = 1;
    }
    public override void ConsumEffect()
    {
        EndlessManager.oppCashDelta -= 5;
        EndlessManager.oppEnerDelta -= 5;
    }
}
public class Flashbang : EdItemBase
{
    public Flashbang()
    {
        name = "闪光弹";
        EdItem = EdItem.Flashbang;
        price = 25;
    }
    public override void ConsumEffect()
    {
        EndlessManager.EnterNextFloor();
    }
}
public class Flare : EdItemBase
{
    public Flare()
    {
        name = "信号弹";
        EdItem = EdItem.Flare;
        price = -1;//价格为负数时不会出现在商店里
    }
    public override void ConsumEffect()
    {
        EndlessManager.OpenShop();
    }
}
