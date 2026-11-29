using System;
using System.Collections.Generic;
using System.Text;

using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Healer : Hero
    {
        public Healer()
            : base("Healer", 120, 110, 30, 55, 50, 65, DamageType.Magical)
        {
            Skills.Add(new HeroSkill("Heal", DamageType.Magical, 0, 20, TargetType.Self, healPercent: 0.35));
            Skills.Add(new HeroSkill("Holy Light", DamageType.Magical, 1.8, 25, TargetType.Single));
            Skills.Add(new HeroSkill("Holy Nova", DamageType.Magical, 1.0, 25, TargetType.All));
        }
    }
}