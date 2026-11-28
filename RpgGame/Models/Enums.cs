using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Models
{
    public enum DamageType
    {
        None,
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