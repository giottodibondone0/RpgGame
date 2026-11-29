using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Knight : Hero
    {
        public Knight()
            : base("Knight", 125, 70, 60, 30, 60, 45, DamageType.Physical)
        {
            Skills.Add(new HeroSkill("Power Slash", DamageType.Physical, 1.4, 15, TargetType.Single));
            Skills.Add(new HeroSkill("Sword Sweep", DamageType.Physical, 1.0, 22, TargetType.All));
            Skills.Add(new HeroSkill("Second Wind", DamageType.Physical, 0, 18, TargetType.Self, healPercent: 0.25));
        }
    }
}