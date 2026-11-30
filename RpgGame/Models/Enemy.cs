using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Models
{
    public class Enemy : Character
    {
        public WeaknessType Weakness { get; }
        public DamageType AttackType { get; }
        public int XpReward { get; }
        public bool IsBoss { get; }
        public EnemySkill? Skill { get; }
        public bool RewardsGranted { get; set; } = false;
        private readonly Random _random;

        public Enemy(
            string name,
            int hp,
            int physicalAttack,
            int magicalAttack,
            int physicalDefense,
            int magicalDefense,
            WeaknessType weakness,
            DamageType attackType,
            int xpReward,
            Random random,
            bool isBoss ,
            EnemySkill? skill 
            )
            : base(name, hp, physicalAttack, magicalAttack, physicalDefense, magicalDefense)
        {
            Weakness = weakness;
            AttackType = attackType;
            XpReward = xpReward;
            IsBoss = isBoss;
            Skill = skill;
            _random = random;
        }
        private double GetAttackValue(DamageType damageType)
        {
            return damageType == DamageType.Physical ? PhysicalAttack : MagicalAttack;
        }
        private DamageType GetOppositeDamageType(DamageType type)
        {
            return type == DamageType.Physical ? DamageType.Magical : DamageType.Physical;
        }

        public override double WeaknessMultiplier(DamageType type)
        {
            bool isWeak = (Weakness == WeaknessType.Physical && type == DamageType.Physical)
                       || (Weakness == WeaknessType.Magical && type == DamageType.Magical);

            return isWeak ? 1.25 : 1.0;
        }
        public PotionType RollPotionDrop()
        {
            if (IsBoss)
            {
                return _random.Next(2) == 0 ? PotionType.Health : PotionType.Mana;
            }
            if (_random.Next(100) < 25)
            {
                return _random.Next(2) == 0 ? PotionType.Health : PotionType.Mana;
            }

            return PotionType.None;
        }

        public void TakeTurn(Hero hero, IEnumerable<Enemy> allEnemies)
        {
            if (Skill != null && _random.NextDouble() < 0.5)
            {
                if (Skill.HealFlat > 0)
                {
                    Enemy? lowestHpEnemy = null;

                    foreach (var enemy in allEnemies)
                    {
                        if (enemy == null || enemy.Hp <= 0) 
                            continue;

                        if (lowestHpEnemy == null || enemy.Hp < lowestHpEnemy.Hp)
                        {
                            lowestHpEnemy = enemy;
                        }
                    }

                    if (lowestHpEnemy != null)  
                    {
                        lowestHpEnemy.Heal(Skill.HealFlat);
                    }
                }
                else
                {
                    hero.TakeHit(GetAttackValue(Skill.DamageType), Skill.Multiplier, Skill.DamageType,Skill.IgnoreDefensePercent);
                    if (Skill.DualDamage)
                    {
                        DamageType secondaryType = GetOppositeDamageType(Skill.DamageType);
                        hero.TakeHit(GetAttackValue(secondaryType),
                            Skill.Multiplier, secondaryType, 
                            Skill.IgnoreDefensePercent);
                    }
                    if(Skill.SelfHealFlat > 0)
                    {
                        Heal(Skill.SelfHealFlat);
                    }
                    if (Skill.ManaDrain > 0)
                    {
                        hero.DrainMana(Skill.ManaDrain);
                    }
                }
            }
            else
            {
                hero.TakeHit(GetAttackValue(AttackType),1.0, AttackType);
            }

        }
    }
}
