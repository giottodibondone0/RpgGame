using RpgGame.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Story
{
    public class Levels
    {
        private readonly Random _random;

        public Levels(Random random)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public List<StoryLevel> CreateAllLevels()
        {
            return new List<StoryLevel>
            {
                CreateLevel1(),
                CreateLevel2(),
                CreateLevel3(),
                CreateLevel4(),
                CreateLevel5()
            };
        }

        private StoryLevel CreateLevel1()
        {
            var rounds = new List<Round>
    {
        new Round(
            new List<Enemy>
            {
                new Enemy("Goblin Scout", 55, 61, 10, 14, 10, WeaknessType.Physical, DamageType.Physical, 20, _random, false, EnemySkills.QuickStab),
                new Enemy("Goblin Archer", 50, 59, 10, 10, 14, WeaknessType.Physical, DamageType.Physical, 18, _random, false,EnemySkills.PiercingShot)
            },
            "حوار بداية الجولة الأولى - Goblin Camp"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Goblin Brute", 82, 65, 10, 20, 8, WeaknessType.Magical, DamageType.Physical, 30, _random, false, EnemySkills.ClubSmash),
                new Enemy("Goblin Shaman", 59, 10, 61, 10, 20, WeaknessType.Physical, DamageType.Magical, 22, _random, false, EnemySkills.MinorHeal)
            },
            "حوار بداية الجولة الثانية - Goblin Camp"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Goblin Chief", 137, 69, 45, 22, 16, WeaknessType.None, DamageType.Physical, 60, _random, true, EnemySkills.ChiefSmash)
            },
            "حوار بداية الجولة الثالثة - Goblin Chief"
        )
    };

            return new StoryLevel("Goblin Camp", "حوار بداية المرحلة الأولى", rounds);
        }
        private StoryLevel CreateLevel2()
        {
            var rounds = new List<Round>
    {
        new Round(
            new List<Enemy>
            {
                new Enemy("Skeleton Warrior", 76, 67, 10, 22, 12, WeaknessType.Magical, DamageType.Physical, 32, _random, false, EnemySkills.BoneSlash),
                new Enemy("Skeleton Archer", 66, 65, 10, 14, 18, WeaknessType.Physical, DamageType.Physical, 27, _random, false, EnemySkills.PiercingBone)
            },
            "حوار بداية الجولة الأولى - Skeleton Crypt"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Skeleton Warrior", 76, 67, 10, 22, 12, WeaknessType.Magical, DamageType.Physical, 32, _random, false, EnemySkills.BoneSlash),
                new Enemy("Skeleton Mage", 72, 10, 67, 14, 28, WeaknessType.Physical, DamageType.Magical, 29, _random, false, EnemySkills.DarkBolt)
            },
            "حوار بداية الجولة الثانية - Skeleton Crypt"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Skeleton Lord", 154, 50, 68, 26, 22, WeaknessType.None, DamageType.Magical, 80, _random, true,EnemySkills.SoulDrain)
            },
            "حوار بداية الجولة الثالثة - Skeleton Lord"
        )
    };

            return new StoryLevel("Skeleton Crypt", "حوار بداية المرحلة الثانية", rounds);
        }
        private StoryLevel CreateLevel3()
        {
            var rounds = new List<Round>
    {
        new Round(
            new List<Enemy>
            {
                new Enemy("Orc Grunt", 92, 66, 10, 24, 14, WeaknessType.Magical, DamageType.Physical, 42, _random, false, EnemySkills.HeavyCleave),
                new Enemy("Orc Berserker", 81, 68, 10, 18, 14, WeaknessType.Magical, DamageType.Physical, 37, _random, false, EnemySkills.RecklessSwing)
            },
            "حوار بداية الجولة الأولى - Orc Stronghold"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Orc Berserker", 81, 68, 10, 18, 14, WeaknessType.Magical, DamageType.Physical, 37, _random, false,EnemySkills.RecklessSwing),
                new Enemy("Orc Shaman", 75, 12, 64, 16, 30, WeaknessType.Physical, DamageType.Magical, 34, _random, false,EnemySkills.TotemHeal)
            },
            "حوار بداية الجولة الثانية - Orc Stronghold"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Orc Warlord", 167, 72, 30, 30, 22, WeaknessType.None, DamageType.Physical, 100, _random, true, EnemySkills.CrushingBlow)
            },
            "حوار بداية الجولة الثالثة - Orc Warlord"
        )
    };

            return new StoryLevel("Orc Stronghold", "حوار بداية المرحلة الثالثة", rounds);
        }
        private StoryLevel CreateLevel4()
        {
            var rounds = new List<Round>
    {
        new Round(
            new List<Enemy>
            {
                new Enemy("Shadow Stalker", 103, 74, 10, 26, 20, WeaknessType.Magical, DamageType.Physical, 46, _random, false, EnemySkills.Ambush),
                new Enemy("Shadow Stalker", 103, 74, 10, 26, 20, WeaknessType.Magical, DamageType.Physical, 46, _random, false,EnemySkills.Ambush)
            },
            "حوار بداية الجولة الأولى - Shadow Forest"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Shadow Stalker", 103, 74, 10, 26, 20, WeaknessType.Magical, DamageType.Physical, 46, _random, false, EnemySkills.Ambush),
                new Enemy("Shadow Wraith", 90, 12, 76, 16, 38, WeaknessType.Physical, DamageType.Magical, 42, _random, false,EnemySkills.FearCurse)
            },
            "حوار بداية الجولة الثانية - Shadow Forest"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Shadow Knight", 197, 78, 70, 32, 28, WeaknessType.None, DamageType.Physical, 120, _random, true, EnemySkills.EclipseStrike)
            },
            "حوار بداية الجولة الثالثة - Shadow Knight"
        )
    };

            return new StoryLevel("Shadow Forest", "حوار بداية المرحلة الرابعة", rounds);
        }
        private StoryLevel CreateLevel5()
        {
            var rounds = new List<Round>
    {
        new Round(
            new List<Enemy>
            {
                new Enemy("Abyssal Guard", 136, 76, 10, 32, 24, WeaknessType.Magical, DamageType.Physical, 55, _random, false, EnemySkills.IronStrike),
                new Enemy("Abyssal Sorcerer", 113, 12, 78, 16, 40, WeaknessType.Physical, DamageType.Magical, 45, _random, false, EnemySkills.VoidBlast)
            },
            "حوار بداية الجولة الأولى - The Abyss"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Abyssal Guard", 136, 76, 10, 32, 24, WeaknessType.Magical, DamageType.Physical, 55, _random, false, EnemySkills.IronStrike),
                new Enemy("Abyssal Guard", 136, 76, 10, 32, 24, WeaknessType.Magical, DamageType.Physical, 55, _random, false, EnemySkills.IronStrike)
            },
            "حوار بداية الجولة الثانية - The Abyss"
        ),
        new Round(
            new List<Enemy>
            {
                new Enemy("Abyssal Overlord", 267, 66, 80, 36, 32, WeaknessType.None, DamageType.Magical, 140, _random, true, EnemySkills.Cataclysm)
            },
            "حوار بداية الجولة الثالثة - Abyssal Overlord"
        )
    };

            return new StoryLevel("The Abyss", "حوار بداية المرحلة الخامسة", rounds);
        }
    }
}
