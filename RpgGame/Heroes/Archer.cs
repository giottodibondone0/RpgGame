using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Archer : Hero
    {
        public Archer()
            : base("Archer", 115, 80, 70, 30, 48, 45, DamageType.Physical)
        {
            Skills.Add(new HeroSkill("Precision Shot", DamageType.Physical, 1.4, 15, TargetType.Single));
            Skills.Add(new HeroSkill("Arrow Rain", DamageType.Physical, 1.0, 22, TargetType.All));
            Skills.Add(new HeroSkill("Power Shot", DamageType.Physical, 1.8, 25, TargetType.Single));
        }
    }
}