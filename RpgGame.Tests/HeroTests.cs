using System;
using System.Collections.Generic;
using RpgGame.Heroes;
using RpgGame.Models;
using Xunit;

public class HeroTests
{
    // وحش للتجارب: HP ودفاع نحددهم
    private static Enemy Dummy(int hp, int physicalDefense, int magicalDefense,
        WeaknessType weakness = WeaknessType.None)
    {
        return new Enemy("Dummy", hp, 10, 10, physicalDefense, magicalDefense,
            weakness, DamageType.Physical, 10, new Random(1), false, null);
    }

    // ---------- الضربة العادية ----------

    [Fact]
    public void BasicAttack_Physical_UsesPhysicalAttack()
    {
        var knight = new Knight();
        var target = Dummy(100, 14, 10, WeaknessType.Physical);

        knight.BasicAttack(target);

        Assert.Equal(42, target.Hp);       // (60 - 14) × 1.25 = 57.5 ← 58
    }

    [Fact]
    public void BasicAttack_Magical_UsesMagicalAttack()
    {
        var mage = new Mage();
        var target = Dummy(100, 10, 10);

        mage.BasicAttack(target);

        Assert.Equal(35, target.Hp);       // 75 - 10 = 65
    }

    // ---------- المهارات ----------

    [Fact]
    public void UseSkill_PowerSlash_OnWeakScout_KillsAndSpendsMana()
    {
        var knight = new Knight();
        var scout = new Enemy("Scout", 55, 61, 10, 14, 10, WeaknessType.Physical,
            DamageType.Physical, 20, new Random(1), false, null);

        bool ok = knight.UseSkill(0, new List<Character> { scout });

        Assert.True(ok);
        Assert.Equal(55, knight.Mana);     // 70 - 15
        Assert.Equal(0, scout.Hp);         // الضرر 88
        Assert.False(scout.IsAlive());
    }

    [Fact]
    public void UseSkill_SwordSweep_HitsEachTargetSeparately()
    {
        var knight = new Knight();
        var scout = Dummy(100, 14, 10, WeaknessType.Physical);
        var archer = Dummy(100, 10, 14, WeaknessType.Physical);

        bool ok = knight.UseSkill(1, new List<Character> { scout, archer });

        Assert.True(ok);
        Assert.Equal(48, knight.Mana);     // 70 - 22
        Assert.Equal(42, scout.Hp);        // 57.5 ← 58
        Assert.Equal(37, archer.Hp);       // 62.5 ← 63
    }

    [Fact]
    public void UseSkill_WithEmptyTargets_ReturnsFalseAndKeepsMana()
    {
        var knight = new Knight();

        bool ok = knight.UseSkill(0, new List<Character>());

        Assert.False(ok);
        Assert.Equal(70, knight.Mana);
    }

    [Fact]
    public void UseSkill_WithNullTargets_ReturnsFalseAndKeepsMana()
    {
        var knight = new Knight();

        bool ok = knight.UseSkill(0, null!);

        Assert.False(ok);
        Assert.Equal(70, knight.Mana);
    }

    [Fact]
    public void UseSkill_WithInvalidIndex_ReturnsFalse()
    {
        var knight = new Knight();
        var target = Dummy(100, 10, 10);

        Assert.False(knight.UseSkill(5, new List<Character> { target }));
        Assert.False(knight.UseSkill(-1, new List<Character> { target }));
        Assert.Equal(70, knight.Mana);
    }

    [Fact]
    public void UseSkill_WithNotEnoughMana_ReturnsFalseAndKeepsMana()
    {
        var knight = new Knight();
        var target = Dummy(1000, 14, 10);

        for (int i = 0; i < 4; i++)
        {
            Assert.True(knight.UseSkill(0, new List<Character> { target }));
        }
        Assert.Equal(10, knight.Mana);     // 70 - 4 × 15

        int hpBefore = target.Hp;
        bool ok = knight.UseSkill(0, new List<Character> { target });

        Assert.False(ok);
        Assert.Equal(10, knight.Mana);
        Assert.Equal(hpBefore, target.Hp);
    }

    [Fact]
    public void UseSkill_SecondWind_HealsQuarterOfMaxHp()
    {
        var knight = new Knight();
        knight.DamageTaken(35);            // الـ HP = 90

        bool ok = knight.UseSkill(2, new List<Character>());

        Assert.True(ok);
        Assert.Equal(121, knight.Hp);      // 125 × 0.25 = 31.25 ← 31
        Assert.Equal(52, knight.Mana);     // 70 - 18
    }

    [Fact]
    public void UseSkill_SecondWind_AtFullHp_ReturnsFalseAndKeepsMana()
    {
        var knight = new Knight();

        bool ok = knight.UseSkill(2, new List<Character>());

        Assert.False(ok);
        Assert.Equal(70, knight.Mana);
    }

    [Fact]
    public void UseSkill_ShieldSlam_UsesDefenseAsAttack()
    {
        var tank = new Tank();
        var target = Dummy(100, 14, 10);

        bool ok = tank.UseSkill(2, new List<Character> { target });

        Assert.True(ok);
        Assert.Equal(68, tank.Mana);       // 90 - 22
        Assert.Equal(40, target.Hp);       // 62 × 1.2 = 74.4، ناقص 14 = 60.4 ← 60
    }

    // ---------- البوشنز ----------

    [Fact]
    public void UsePotion_Health_HealsFortyPercentOfMaxHp()
    {
        var knight = new Knight();
        knight.DamageTaken(85);            // الـ HP = 40

        bool ok = knight.UsePotion(PotionType.Health);

        Assert.True(ok);
        Assert.Equal(90, knight.Hp);       // 40 + 50
        Assert.Equal(1, knight.HealthPotions);
    }

    [Fact]
    public void UsePotion_Health_AtFullHp_ReturnsFalseAndKeepsPotion()
    {
        var knight = new Knight();

        bool ok = knight.UsePotion(PotionType.Health);

        Assert.False(ok);
        Assert.Equal(2, knight.HealthPotions);
    }

    [Fact]
    public void UsePotion_Health_WhenNoneLeft_ReturnsFalse()
    {
        var knight = new Knight();
        knight.DamageTaken(100);           // الـ HP = 25
        Assert.True(knight.UsePotion(PotionType.Health));   // 75
        Assert.True(knight.UsePotion(PotionType.Health));   // 125
        Assert.Equal(0, knight.HealthPotions);

        knight.DamageTaken(50);            // الـ HP = 75
        bool ok = knight.UsePotion(PotionType.Health);

        Assert.False(ok);
        Assert.Equal(75, knight.Hp);
    }

    [Fact]
    public void UsePotion_Mana_RestoresHalfOfMaxMana()
    {
        var knight = new Knight();
        var target = Dummy(1000, 14, 10);
        for (int i = 0; i < 4; i++)
            knight.UseSkill(0, new List<Character> { target });   // المانا = 10

        bool ok = knight.UsePotion(PotionType.Mana);

        Assert.True(ok);
        Assert.Equal(45, knight.Mana);     // 10 + 35
        Assert.Equal(0, knight.ManaPotions);
    }

    [Fact]
    public void UsePotion_Mana_AtFullMana_ReturnsFalseAndKeepsPotion()
    {
        var knight = new Knight();

        bool ok = knight.UsePotion(PotionType.Mana);

        Assert.False(ok);
        Assert.Equal(1, knight.ManaPotions);
    }

    [Fact]
    public void AddPotion_Health_StopsAtMax()
    {
        var knight = new Knight();                     // يبدأ بـ 2

        Assert.True(knight.AddPotion(PotionType.Health));    // 3
        Assert.False(knight.AddPotion(PotionType.Health));   // ممتلي
        Assert.Equal(3, knight.HealthPotions);
    }

    [Fact]
    public void AddPotion_Mana_StopsAtMax()
    {
        var knight = new Knight();                     // يبدأ بـ 1

        Assert.True(knight.AddPotion(PotionType.Mana));      // 2
        Assert.True(knight.AddPotion(PotionType.Mana));      // 3
        Assert.False(knight.AddPotion(PotionType.Mana));     // ممتلي
        Assert.Equal(3, knight.ManaPotions);
    }

    // ---------- الـ XP والـ Level Up ----------

    [Fact]
    public void GainXp_99_DoesNotLevelUp()
    {
        var knight = new Knight();

        int levels = knight.GainXp(99);

        Assert.Equal(0, levels);
        Assert.Equal(1, knight.HeroLevel);
    }

    [Fact]
    public void GainXp_100_LevelsUpOnceWithKnightStats()
    {
        var knight = new Knight();

        int levels = knight.GainXp(100);

        Assert.Equal(1, levels);
        Assert.Equal(2, knight.HeroLevel);
        Assert.Equal(133, knight.MaxHp);
        Assert.Equal(133, knight.Hp);
        Assert.Equal(75, knight.MaxMana);
        Assert.Equal(75, knight.Mana);
        Assert.Equal(62, knight.PhysicalAttack);
        Assert.Equal(31, knight.MagicalAttack);
        Assert.Equal(61, knight.PhysicalDefense);
        Assert.Equal(46, knight.MagicalDefense);
    }

    [Fact]
    public void GainXp_250_LevelsUpTwice()
    {
        var knight = new Knight();

        int levels = knight.GainXp(250);

        Assert.Equal(2, levels);
        Assert.Equal(3, knight.HeroLevel);
    }

    [Fact]
    public void GainXp_AccumulatesAcrossCalls()
    {
        var knight = new Knight();

        Assert.Equal(0, knight.GainXp(60));
        Assert.Equal(1, knight.GainXp(60));            // المجموع 120
        Assert.Equal(2, knight.HeroLevel);
    }

    [Fact]
    public void LevelUp_Mage_BoostsMagicalAttackMore()
    {
        var mage = new Mage();

        mage.GainXp(100);

        Assert.Equal(118, mage.MaxHp);
        Assert.Equal(115, mage.MaxMana);
        Assert.Equal(26, mage.PhysicalAttack);         // +1
        Assert.Equal(77, mage.MagicalAttack);          // +2
        Assert.Equal(46, mage.PhysicalDefense);
        Assert.Equal(56, mage.MagicalDefense);
    }

    // ---------- الاسترجاع والمانا ----------

    [Fact]
    public void Recover_40Percent_ClampsAtMax()
    {
        var knight = new Knight();
        var target = Dummy(1000, 14, 10);
        knight.UseSkill(0, new List<Character> { target });   // المانا = 55
        knight.DamageTaken(35);                                // الـ HP = 90

        knight.Recover(0.4);

        Assert.Equal(125, knight.Hp);      // 90 + 50 ← 125
        Assert.Equal(70, knight.Mana);     // 55 + 28 ← 70
    }

    [Fact]
    public void Recover_40Percent_AddsPartialAmount()
    {
        var knight = new Knight();
        var target = Dummy(1000, 14, 10);
        for (int i = 0; i < 4; i++)
            knight.UseSkill(0, new List<Character> { target });   // المانا = 10
        knight.DamageTaken(100);                                   // الـ HP = 25

        knight.Recover(0.4);

        Assert.Equal(75, knight.Hp);       // 25 + 50
        Assert.Equal(38, knight.Mana);     // 10 + 28
    }

    [Fact]
    public void Recover_100Percent_RestoresEverything()
    {
        var knight = new Knight();
        var target = Dummy(1000, 14, 10);
        for (int i = 0; i < 4; i++)
            knight.UseSkill(0, new List<Character> { target });
        knight.DamageTaken(100);

        knight.Recover(1.0);

        Assert.Equal(125, knight.Hp);
        Assert.Equal(70, knight.Mana);
    }

    [Fact]
    public void DrainMana_ReducesManaAndStopsAtZero()
    {
        var knight = new Knight();

        knight.DrainMana(10);
        Assert.Equal(60, knight.Mana);

        knight.DrainMana(500);
        Assert.Equal(0, knight.Mana);

        knight.DrainMana(-5);                          // قيمة سالبة تتجاهل
        Assert.Equal(0, knight.Mana);
    }
}