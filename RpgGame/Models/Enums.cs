using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Models
{
    public enum WeaknessType
    {
        None,
        Physical,
        Magical
    }
    public enum DamageType
    {
        Physical,
        Magical
    }

    public enum TargetType
    {
        Single,
        All,
        Self
    }

    public enum PotionType
    {
        None,
        Health,
        Mana
    }
}