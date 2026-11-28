using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Models
{
    public class EnemySkill : Skill
    {
        public double IgnoreDefensePercent { get; }
        public int HealFlat { get; }
        public int SelfHealFlat { get; }
        public int ManaDrain { get; }
        public bool DualDamage { get; }

        public EnemySkill(
            string name,
            DamageType damageType,
            double multiplier,
            double ignoreDefensePercent = 0,
            int healFlat = 0,
            int selfHealFlat = 0,
            int manaDrain = 0,
            bool dualDamage = false)
            : base(name, damageType, multiplier)
        {
            IgnoreDefensePercent = ignoreDefensePercent;
            HealFlat = healFlat;
            SelfHealFlat = selfHealFlat;
            ManaDrain = manaDrain;
            DualDamage = dualDamage;
        }
    }
}
