using System;
using System.Collections.Generic;
using System.Text;

using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Healer : Hero
    {
        public Healer()
            : base("Healer", 110, 85, 30, 55, 45, 45, DamageType.Magical)
        {
            Skills.Add(new HeroSkill("Heal", DamageType.None, 0, 20, TargetType.Self, healPercent: 0.35));
            Skills.Add(new HeroSkill("Holy Light", DamageType.Magical, 1.8, 25, TargetType.Single));
            Skills.Add(new HeroSkill("Holy Nova", DamageType.Magical, 1.0, 25, TargetType.All));
        }
    }
}