using System;
using System.Collections.Generic;
using System.Text;

using RpgGame.Models;

namespace RpgGame.Heroes
{
    public class Tank : Hero
    {
        public Tank()
            : base("Tank", 150, 90, 50, 25, 62, 60, DamageType.Physical)
        {
            Skills.Add(new HeroSkill("Hammer Smash", DamageType.Physical, 1.4, 15, TargetType.Single));
            Skills.Add(new HeroSkill("Ground Slam", DamageType.Physical, 1.0, 22, TargetType.All));
            Skills.Add(new HeroSkill("Shield Slam", DamageType.Physical, 1.0, 22, TargetType.Single, powerFromDefense: true));
        }
    }
}