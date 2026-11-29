using RpgGame.Models;
using Xunit;

public class CharacterTests
{
    // كلاس مؤقت للاختبار بس: بيخلّينا نعمل Character (لأنه abstract)
    private class TestChar : Character
    {
        public TestChar(int hp, int physicalDefense, int magicalDefense)
            : base("Test", hp, 0, 0, physicalDefense, magicalDefense)
        {
        }
    }

    [Fact]
    public void TakeHit_WhenDamageBelowMinimum_DealsFive()
    {
        var target = new TestChar(100, 60, 0);

        int damage = target.TakeHit(59, 1.0, DamageType.Physical);

        Assert.Equal(5, damage);
        Assert.Equal(95, target.Hp);
    }

    [Fact]
    public void TakeHit_WithoutWeakness_Deals54()
    {
        var target = new TestChar(100, 30, 0);

        int damage = target.TakeHit(60, 1.4, DamageType.Physical);

        Assert.Equal(54, damage);
    }

    [Fact]
    public void TakeHit_IgnoringDefense_Deals35()
    {
        var target = new TestChar(100, 60, 0);

        int damage = target.TakeHit(59, 1.3, DamageType.Physical, 0.3);

        Assert.Equal(35, damage);
    }

    [Fact]
    public void TakeHit_MagicalAttack_UsesMagicalDefense()
    {
        var target = new TestChar(100, 100, 10);

        int damage = target.TakeHit(50, 1.0, DamageType.Magical);

        Assert.Equal(40, damage);
    }

    [Fact]
    public void DamageTaken_MoreThanHp_ClampsToZeroAndDies()
    {
        var target = new TestChar(100, 0, 0);

        int remaining = target.DamageTaken(500);

        Assert.Equal(0, remaining);
        Assert.Equal(0, target.Hp);
        Assert.False(target.IsAlive());
    }

    [Fact]
    public void DamageTaken_ReturnsRemainingHp()
    {
        var target = new TestChar(100, 0, 0);

        int remaining = target.DamageTaken(30);

        Assert.Equal(70, remaining);
        Assert.True(target.IsAlive());
    }

    [Fact]
    public void Heal_AboveMax_ClampsToMaxAndReturnsActualAmount()
    {
        var target = new TestChar(100, 0, 0);
        target.DamageTaken(30);

        int healed = target.Heal(500);

        Assert.Equal(30, healed);
        Assert.Equal(100, target.Hp);
    }

    [Fact]
    public void Heal_ZeroAmount_DoesNothing()
    {
        var target = new TestChar(100, 0, 0);
        target.DamageTaken(30);

        int healed = target.Heal(0);

        Assert.Equal(0, healed);
        Assert.Equal(70, target.Hp);
    }
}