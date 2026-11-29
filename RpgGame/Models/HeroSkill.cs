using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Models
{
    public class HeroSkill : Skill
    {
        public int ManaCost { get; }
        public TargetType TargetType { get; }
        public double HealPercent { get; }
        public bool PowerFromDefense { get; }

        public double IgnoreDefense { get; }

        public HeroSkill(
            string name,
            DamageType damageType,
            double multiplier,
            int manaCost,
            TargetType targetType,
            double healPercent = 0,
            bool powerFromDefense = false,
            double ignoreDefense = 0)
            : base(name, damageType, multiplier)
        {
            ManaCost = manaCost;
            TargetType = targetType;
            HealPercent = healPercent;
            PowerFromDefense = powerFromDefense;
            IgnoreDefense = ignoreDefense;
        }
    }
}