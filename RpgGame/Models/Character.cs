
using System;
using RpgGame.Utils;

namespace RpgGame.Models
{
    public abstract class Character
    {
        public string Name { get; protected set; }
        public int Hp { get; protected set; }
        public int MaxHp { get; protected set; }
        public int PhysicalAttack { get; protected set; }
        public int MagicalAttack { get; protected set; }
        public int PhysicalDefense { get; protected set; }
        public int MagicalDefense { get; protected set; }

        protected Character(
            string name,
            int maxHp,
            int physicalAttack,
            int magicalAttack,
            int physicalDefense,
            int magicalDefense)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            PhysicalAttack = physicalAttack;
            MagicalAttack = magicalAttack;
            PhysicalDefense = physicalDefense;
            MagicalDefense = magicalDefense;
        }

        public bool IsAlive()
        {
            return Hp > 0;
        }

        public int DamageTaken(int amount)
        {
            Hp = Math.Max(0, Hp - amount);
            return Hp;
        }

        public int Heal(int amount)
        {
            if (amount <= 0)
                return 0;
            int previousHp = Hp;
            Hp = Math.Min(MaxHp, Hp + amount);
            return Hp - previousHp;
        }

        public virtual double WeaknessMultiplier(DamageType type) => 1.0;

        public int TakeHit(double attackValue, double multiplier, DamageType type, double ignoreDefense = 0)
        {
            double defense = (type == DamageType.Physical) ? PhysicalDefense : MagicalDefense;
            defense *= (1.0 - ignoreDefense);

            double weakness = WeaknessMultiplier(type);
            double raw = (attackValue * multiplier - defense) * weakness;
            int damage = MathUtil.RoundHalfUp(Math.Max(5.0, raw));

            DamageTaken(damage);
            return damage;
        }
    }
}