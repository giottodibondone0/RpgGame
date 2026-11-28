using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Models
{
    public abstract class Skill
    {
        public string Name { get; }
        public DamageType DamageType { get; }
        public double Multiplier { get; }

        protected Skill(string name, DamageType damageType, double multiplier)
        {
            Name = name;
            DamageType = damageType;
            Multiplier = multiplier;
        }
    }
}
