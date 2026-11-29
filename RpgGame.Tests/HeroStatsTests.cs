using RpgGame.Heroes;
using RpgGame.Models;
using Xunit;

public class HeroStatsTests
{
    private static void AssertStats(Hero hero, int hp, int mana,
        int physicalAttack, int magicalAttack,
        int physicalDefense, int magicalDefense, DamageType basicType)
    {
        Assert.Equal(hp, hero.MaxHp);
        Assert.Equal(hp, hero.Hp);
        Assert.Equal(mana, hero.MaxMana);
        Assert.Equal(mana, hero.Mana);
        Assert.Equal(physicalAttack, hero.PhysicalAttack);
        Assert.Equal(magicalAttack, hero.MagicalAttack);
        Assert.Equal(physicalDefense, hero.PhysicalDefense);
        Assert.Equal(magicalDefense, hero.MagicalDefense);
        Assert.Equal(basicType, hero.BasicAttackType);

        Assert.Equal(1, hero.HeroLevel);
        Assert.Equal(0, hero.Xp);
        Assert.Equal(2, hero.HealthPotions);
        Assert.Equal(1, hero.ManaPotions);
        Assert.Equal(3, hero.Skills.Count);
    }

    private static void AssertSkill(Hero hero, int index, string name,
        int manaCost, double multiplier, TargetType target)
    {
        HeroSkill skill = hero.Skills[index];
        Assert.Equal(name, skill.Name);
        Assert.Equal(manaCost, skill.ManaCost);
        Assert.Equal(multiplier, skill.Multiplier);
        Assert.Equal(target, skill.TargetType);
    }

    [Fact]
    public void Knight_MatchesRules()
    {
        var h = new Knight();
        AssertStats(h, 125, 70, 60, 30, 60, 45, DamageType.Physical);
        AssertSkill(h, 0, "Power Slash", 15, 1.4, TargetType.Single);
        AssertSkill(h, 1, "Sword Sweep", 22, 1.0, TargetType.All);
        AssertSkill(h, 2, "Second Wind", 18, 0, TargetType.Self);
        Assert.Equal(0.25, h.Skills[2].HealPercent);
    }

    [Fact]
    public void Archer_MatchesRules()
    {
        var h = new Archer();
        AssertStats(h, 115, 80, 70, 30, 48, 45, DamageType.Physical);
        AssertSkill(h, 0, "Precision Shot", 15, 1.4, TargetType.Single);
        AssertSkill(h, 1, "Arrow Rain", 22, 1.0, TargetType.All);
        AssertSkill(h, 2, "Power Shot", 25, 1.8, TargetType.Single);
    }

    [Fact]
    public void Mage_MatchesRules()
    {
        var h = new Mage();
        AssertStats(h, 110, 110, 25, 75, 45, 55, DamageType.Magical);
        AssertSkill(h, 0, "Fireball", 18, 1.4, TargetType.Single);
        AssertSkill(h, 1, "Chain Lightning", 25, 1.0, TargetType.All);
        AssertSkill(h, 2, "Meteor", 30, 1.8, TargetType.Single);
    }

    [Fact]
    public void Assassin_MatchesRules()
    {
        var h = new Assassin();
        AssertStats(h, 110, 85, 75, 30, 45, 45, DamageType.Physical);
        AssertSkill(h, 0, "Backstab", 20, 1.6, TargetType.Single);
        AssertSkill(h, 1, "Fan of Knives", 22, 0.9, TargetType.All);
        AssertSkill(h, 2, "Assassinate", 28, 2.0, TargetType.Single);
    }

    [Fact]
    public void Healer_MatchesRules()
    {
        var h = new Healer();
        AssertStats(h, 120, 110, 30, 55, 50, 65, DamageType.Magical);
        AssertSkill(h, 0, "Heal", 20, 0, TargetType.Self);
        Assert.Equal(0.35, h.Skills[0].HealPercent);
        AssertSkill(h, 1, "Holy Light", 25, 1.8, TargetType.Single);
        AssertSkill(h, 2, "Holy Nova", 25, 1.0, TargetType.All);
    }

    [Fact]
    public void Tank_MatchesRules()
    {
        var h = new Tank();
        AssertStats(h, 150, 90, 50, 25, 62, 60, DamageType.Physical);
        AssertSkill(h, 0, "Hammer Smash", 15, 1.4, TargetType.Single);
        AssertSkill(h, 1, "Ground Slam", 22, 1.0, TargetType.All);
        AssertSkill(h, 2, "Shield Slam", 22, 1.0, TargetType.Single);
        Assert.True(h.Skills[2].PowerFromDefense);
    }
}