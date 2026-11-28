using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Mage : Hero
    {
        public Mage()
            : base("Mage", 110, 110, 25, 75, 45, 55, DamageType.Magical)
        {
            Skills.Add(new HeroSkill("Fireball", DamageType.Magical, 1.4, 18, TargetType.Single));
            Skills.Add(new HeroSkill("Chain Lightning", DamageType.Magical, 1.0, 25, TargetType.All));
            Skills.Add(new HeroSkill("Meteor", DamageType.Magical, 1.8, 30, TargetType.Single));
        }
    }
}