using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Assassin : Hero
    {
        public Assassin()
            : base("Assassin", 120, 110, 75, 30, 50, 65, DamageType.Physical)
        {
            Skills.Add(new HeroSkill("Backstab", DamageType.Physical, 1.6, 20, TargetType.Single));
            Skills.Add(new HeroSkill("Fan of Knives", DamageType.Physical, 0.9, 22, TargetType.All));
            Skills.Add(new HeroSkill("Assassinate", DamageType.Physical, 2.0, 28, TargetType.Single));
        }
    }
}