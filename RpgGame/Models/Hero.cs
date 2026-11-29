using System;
using System.Linq;
using System.Collections.Generic;
using RpgGame.Utils;

namespace RpgGame.Models
{
    public abstract class Hero : Character
    {
        public const int MaxPotions = 3;

        public int Mana { get; protected set; }
        public int MaxMana { get; protected set; }
        public int Xp { get; protected set; }
        public int HeroLevel { get; protected set; }
        public int HealthPotions { get; protected set; }
        public int ManaPotions { get; protected set; }
        public DamageType BasicAttackType { get; protected set; }
        public List<HeroSkill> Skills { get; protected set; }

        protected Hero(
            string name,
            int maxHp,
            int maxMana,
            int physicalAttack,
            int magicalAttack,
            int physicalDefense,
            int magicalDefense,
            DamageType basicAttackType)
            : base(name, maxHp, physicalAttack, magicalAttack, physicalDefense, magicalDefense)
        {
            MaxMana = maxMana;
            Mana = maxMana;
            Xp = 0;
            HeroLevel = 1;
            HealthPotions = 2;
            ManaPotions = 1;
            BasicAttackType = basicAttackType;
            Skills = new List<HeroSkill>();
        }

        public void BasicAttack(Character target)
        {
            int attackStat = (BasicAttackType == DamageType.Physical) ? PhysicalAttack : MagicalAttack;
            target.TakeHit(attackStat, 1.0, BasicAttackType);
        }

        public bool UseSkill(int index, IEnumerable<Character> targets)
        {
            if (index < 0 || index >= Skills.Count)
                return false;

            HeroSkill skill = Skills[index];

            if (skill.TargetType == TargetType.Self)
            {
                if (Hp >= MaxHp)
                    return false;        
            }
            else if (targets == null || !targets.Any())
            {
                return false;            
            }

            if (Mana < skill.ManaCost)
                return false;

            Mana -= skill.ManaCost;

            if (skill.TargetType == TargetType.Self)
            {
                Heal(MathUtil.RoundHalfUp(MaxHp * skill.HealPercent));
            }
            else
            {
                double attackValue = skill.PowerFromDefense
                    ? PhysicalDefense * 1.2
                    : (skill.DamageType == DamageType.Physical ? PhysicalAttack : MagicalAttack);

                foreach (Character target in targets)
                {
                    target.TakeHit(attackValue, skill.Multiplier, skill.DamageType);
                }
            }

            return true;
        }

        public bool UsePotion(PotionType kind)
        {
            if (kind == PotionType.Health)
            {
                if (HealthPotions <= 0 || Hp >= MaxHp)
                    return false;

                HealthPotions--;
                Heal(MathUtil.RoundHalfUp(MaxHp * 0.40));
                return true;
            }

            if (kind == PotionType.Mana)
            {
                if (ManaPotions <= 0 || Mana >= MaxMana)
                    return false;

                ManaPotions--;
                int amount = MathUtil.RoundHalfUp(MaxMana * 0.50);
                Mana = Math.Min(MaxMana, Mana + amount);
                return true;
            }

            return false;
        }

        public bool AddPotion(PotionType kind)
        {
            if (kind == PotionType.Health)
            {
                if (HealthPotions >= MaxPotions)
                    return false;

                HealthPotions++;
                return true;
            }

            if (kind == PotionType.Mana)
            {
                if (ManaPotions >= MaxPotions)
                    return false;

                ManaPotions++;
                return true;
            }

            return false;
        }

        public int GainXp(int amount)
        {
            Xp += amount;
            int levelsGained = 0;

            while (Xp / 100 >= HeroLevel)
            {
                LevelUp();
                levelsGained++;
            }

            return levelsGained;
        }

        private void LevelUp()
        {
            HeroLevel += 1;
            MaxHp += 8;
            Hp += 8;
            MaxMana += 5;
            Mana += 5;

            if (BasicAttackType == DamageType.Physical)
            {
                PhysicalAttack += 2;
                MagicalAttack += 1;
            }
            else
            {
                MagicalAttack += 2;
                PhysicalAttack += 1;
            }

            PhysicalDefense += 1;
            MagicalDefense += 1;
        }

        public void Recover(double percent)
        {
            Heal(MathUtil.RoundHalfUp(MaxHp * percent));
            int manaGain = MathUtil.RoundHalfUp(MaxMana * percent);
            Mana = Math.Min(MaxMana, Mana + manaGain);
        }

        public void DrainMana(int amount)
        {
            if (amount <= 0)
                return;
            Mana = Math.Max(0, Mana - amount);
        }
    }
}