using System;
using RpgGame.Models;
using Xunit;

public class DamageTests
{
    [Fact]
    public void PowerSlash_OnWeakScout_Deals88()
    {
        var scout = new Enemy("Scout", 55, 61, 10, 14, 10,
            WeaknessType.Physical, DamageType.Physical,
            20, new Random(1), false, null);

        int damage = scout.TakeHit(60, 1.4, DamageType.Physical);

        Assert.Equal(88, damage);
    }
}