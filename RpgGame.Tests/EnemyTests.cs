using System;
using System.Collections.Generic;
using RpgGame.Heroes;
using RpgGame.Models;
using Xunit;

public class EnemyTests
{
    // Random مزيّف: بيرجّع الأرقام اللي إحنا نحددها، عشان النتيجة تبقى معروفة
    private class FakeRandom : Random
    {
        private readonly double _doubleValue;
        private readonly int _intValue;

        public FakeRandom(double doubleValue, int intValue)
        {
            _doubleValue = doubleValue;
            _intValue = intValue;
        }

        // أقل من 0.5 = الوحش يستخدم مهارته، وأكبر = ضربة عادية
        public override double NextDouble() => _doubleValue;

        // بيستخدم في سقوط البوشن
        public override int Next(int maxValue) => _intValue;
    }

    // دالة مساعدة لبناء وحش بسرعة
    private static Enemy Make(
        string name, int hp, int physicalAttack, int magicalAttack,
        int physicalDefense, int magicalDefense,
        WeaknessType weakness, DamageType attackType,
        EnemySkill? skill = null, Random? random = null, bool isBoss = false)
    {
        return new Enemy(name, hp, physicalAttack, magicalAttack,
            physicalDefense, magicalDefense, weakness, attackType,
            10, random ?? new Random(1), isBoss, skill);
    }

    // ---------- الـ weakness ----------

    [Theory]
    [InlineData(WeaknessType.Physical, DamageType.Physical, 1.25)]
    [InlineData(WeaknessType.Physical, DamageType.Magical, 1.0)]
    [InlineData(WeaknessType.Magical, DamageType.Magical, 1.25)]
    [InlineData(WeaknessType.Magical, DamageType.Physical, 1.0)]
    [InlineData(WeaknessType.None, DamageType.Physical, 1.0)]
    [InlineData(WeaknessType.None, DamageType.Magical, 1.0)]
    public void WeaknessMultiplier_ReturnsExpected(
        WeaknessType weakness, DamageType hitType, double expected)
    {
        var enemy = Make("E", 100, 10, 10, 10, 10, weakness, DamageType.Physical);

        Assert.Equal(expected, enemy.WeaknessMultiplier(hitType));
    }

    [Fact]
    public void PowerSlash_OnWeakScout_Deals88()
    {
        var scout = Make("Scout", 55, 61, 10, 14, 10,
            WeaknessType.Physical, DamageType.Physical);

        int damage = scout.TakeHit(60, 1.4, DamageType.Physical);

        Assert.Equal(88, damage);
    }

    [Fact]
    public void PowerSlash_OnBossWithoutWeakness_Deals62()
    {
        var chief = Make("Chief", 137, 69, 45, 22, 16,
            WeaknessType.None, DamageType.Physical, isBoss: true);

        int damage = chief.TakeHit(60, 1.4, DamageType.Physical);

        Assert.Equal(62, damage);
    }

    // ---------- دور الوحش ----------

    [Fact]
    public void TakeTurn_PiercingShot_DealsDamageIgnoringDefense()
    {
        var skill = new EnemySkill("Piercing Shot", DamageType.Physical, 1.3,
            ignoreDefensePercent: 0.3);
        var archer = Make("Archer", 50, 59, 10, 10, 14,
            WeaknessType.Physical, DamageType.Physical, skill, new FakeRandom(0.0, 0));
        var knight = new Knight();

        archer.TakeTurn(knight, new List<Enemy> { archer });

        Assert.Equal(90, knight.Hp);   // 125 - 35
    }

    [Fact]
    public void TakeTurn_NormalAttack_DealsMinimumDamage()
    {
        var skill = new EnemySkill("Piercing Shot", DamageType.Physical, 1.3,
            ignoreDefensePercent: 0.3);
        var archer = Make("Archer", 50, 59, 10, 10, 14,
            WeaknessType.Physical, DamageType.Physical, skill, new FakeRandom(0.9, 0));
        var knight = new Knight();

        archer.TakeTurn(knight, new List<Enemy> { archer });

        Assert.Equal(120, knight.Hp);  // 125 - 5
    }

    [Fact]
    public void TakeTurn_EclipseStrike_HitsPhysicalAndMagical()
    {
        var skill = new EnemySkill("Eclipse Strike", DamageType.Physical, 1.0,
            dualDamage: true);
        var shadowKnight = Make("Shadow Knight", 197, 78, 70, 32, 28,
            WeaknessType.None, DamageType.Physical, skill, new FakeRandom(0.0, 0), true);
        var knight = new Knight();

        shadowKnight.TakeTurn(knight, new List<Enemy> { shadowKnight });

        Assert.Equal(82, knight.Hp);   // 125 - (18 + 25)
    }

    [Fact]
    public void TakeTurn_FearCurse_DamagesAndDrainsMana()
    {
        var skill = new EnemySkill("Fear Curse", DamageType.Magical, 1.2,
            manaDrain: 10);
        var wraith = Make("Wraith", 90, 12, 76, 16, 38,
            WeaknessType.Physical, DamageType.Magical, skill, new FakeRandom(0.0, 0));
        var knight = new Knight();

        wraith.TakeTurn(knight, new List<Enemy> { wraith });

        Assert.Equal(79, knight.Hp);     // 125 - 46
        Assert.Equal(60, knight.Mana);   // 70 - 10
    }

    [Fact]
    public void TakeTurn_SoulDrain_HealsTheEnemyItself()
    {
        var skill = new EnemySkill("Soul Drain", DamageType.Magical, 1.3,
            selfHealFlat: 15);
        var lord = Make("Lord", 154, 50, 68, 26, 22,
            WeaknessType.None, DamageType.Magical, skill, new FakeRandom(0.0, 0), true);
        lord.DamageTaken(50);            // الـ HP = 104
        var knight = new Knight();

        lord.TakeTurn(knight, new List<Enemy> { lord });

        Assert.Equal(82, knight.Hp);     // 125 - 43
        Assert.Equal(119, lord.Hp);      // 104 + 15
    }

    [Fact]
    public void TakeTurn_HealSkill_HealsLowestHpAlly()
    {
        var skill = new EnemySkill("Minor Heal", DamageType.Magical, 0,
            healFlat: 15);
        var shaman = Make("Shaman", 59, 10, 61, 10, 20,
            WeaknessType.Physical, DamageType.Magical, skill, new FakeRandom(0.0, 0));
        var scout = Make("Scout", 55, 61, 10, 14, 10,
            WeaknessType.Physical, DamageType.Physical);
        scout.DamageTaken(15);           // الـ HP = 40
        var knight = new Knight();

        shaman.TakeTurn(knight, new List<Enemy> { scout, shaman });

        Assert.Equal(55, scout.Hp);      // 40 + 15
        Assert.Equal(125, knight.Hp);    // العلاج ما بيضرّش البطل
    }

    [Fact]
    public void TakeTurn_HealSkill_DoesNotExceedMaxHp()
    {
        var skill = new EnemySkill("Minor Heal", DamageType.Magical, 0,
            healFlat: 15);
        var shaman = Make("Shaman", 59, 10, 61, 10, 20,
            WeaknessType.Physical, DamageType.Magical, skill, new FakeRandom(0.0, 0));
        var scout = Make("Scout", 55, 61, 10, 14, 10,
            WeaknessType.Physical, DamageType.Physical);
        scout.DamageTaken(5);            // الـ HP = 50
        var knight = new Knight();

        shaman.TakeTurn(knight, new List<Enemy> { scout, shaman });

        Assert.Equal(55, scout.Hp);      // مش 65
    }

    // ---------- سقوط البوشن ----------

    [Fact]
    public void RollPotionDrop_NormalEnemy_NoDropWhenRollIsHigh()
    {
        var enemy = Make("E", 100, 10, 10, 10, 10,
            WeaknessType.None, DamageType.Physical, null, new FakeRandom(0.0, 99));

        Assert.Equal(PotionType.None, enemy.RollPotionDrop());
    }

    [Fact]
    public void RollPotionDrop_NormalEnemy_DropsHealthWhenRollIsLow()
    {
        var enemy = Make("E", 100, 10, 10, 10, 10,
            WeaknessType.None, DamageType.Physical, null, new FakeRandom(0.0, 0));

        Assert.Equal(PotionType.Health, enemy.RollPotionDrop());
    }

    [Fact]
    public void RollPotionDrop_Boss_AlwaysDrops()
    {
        var boss = Make("Boss", 100, 10, 10, 10, 10,
            WeaknessType.None, DamageType.Physical, null, new Random(7), true);

        for (int i = 0; i < 100; i++)
        {
            Assert.NotEqual(PotionType.None, boss.RollPotionDrop());
        }
    }

    [Fact]
    public void RollPotionDrop_NormalEnemy_DropsAboutQuarterOfTheTime()
    {
        var enemy = Make("E", 100, 10, 10, 10, 10,
            WeaknessType.None, DamageType.Physical, null, new Random(7));

        int drops = 0;
        for (int i = 0; i < 10000; i++)
        {
            if (enemy.RollPotionDrop() != PotionType.None)
                drops++;
        }

        double rate = drops / 10000.0;
        Assert.InRange(rate, 0.22, 0.28);
    }
}