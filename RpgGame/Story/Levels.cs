using RpgGame.Models;
using System;
using System.Collections.Generic;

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
                        new Enemy("Goblin Archer", 50, 59, 10, 10, 14, WeaknessType.Physical, DamageType.Physical, 18, _random, false, EnemySkills.PiercingShot)
                    },
                    "Two goblin lookouts spot you near the camp gate and draw their weapons!"
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Goblin Brute", 82, 65, 10, 20, 8, WeaknessType.Magical, DamageType.Physical, 30, _random, false, EnemySkills.ClubSmash),
                        new Enemy("Goblin Shaman", 59, 10, 61, 10, 20, WeaknessType.Physical, DamageType.Magical, 22, _random, false, EnemySkills.MinorHeal)
                    },
                    "The alarm sounds! A heavy brute charges forward while a shaman chants behind him."
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Goblin Chief", 137, 69, 45, 22, 16, WeaknessType.None, DamageType.Physical, 60, _random, true, EnemySkills.ChiefSmash)
                    },
                    "BOSS FIGHT: The Goblin Chief steps out of his tent, roaring with fury!"
                )
            };

            return new StoryLevel(
                "Goblin Camp",
                "Goblins have been raiding nearby villages. Clear their camp and defeat their chief.",
                rounds
            );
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
                    "Cold air fills the hall as ancient skeletons rise from the dusty floor."
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Skeleton Warrior", 76, 67, 10, 22, 12, WeaknessType.Magical, DamageType.Physical, 32, _random, false, EnemySkills.BoneSlash),
                        new Enemy("Skeleton Mage", 72, 10, 67, 14, 28, WeaknessType.Physical, DamageType.Magical, 29, _random, false, EnemySkills.DarkBolt)
                    },
                    "Dark purple light glows ahead—a Skeleton Mage blocks the inner tomb!"
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Skeleton Lord", 154, 50, 68, 26, 22, WeaknessType.None, DamageType.Magical, 80, _random, true, EnemySkills.SoulDrain)
                    },
                    "BOSS FIGHT: The Skeleton Lord rises from his throne, radiating dark magic!"
                )
            };

            return new StoryLevel(
                "Skeleton Crypt",
                "Beneath the ruins lies an ancient crypt overrun by the undead.",
                rounds
            );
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
                    "War drums echo through the fortress as two fierce orcs rush to meet you!"
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Orc Berserker", 81, 68, 10, 18, 14, WeaknessType.Magical, DamageType.Physical, 37, _random, false, EnemySkills.RecklessSwing),
                        new Enemy("Orc Shaman", 75, 12, 64, 16, 30, WeaknessType.Physical, DamageType.Magical, 34, _random, false, EnemySkills.TotemHeal)
                    },
                    "An Orc Shaman raises a glowing totem to bolster the frontline!"
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Orc Warlord", 167, 72, 30, 30, 22, WeaknessType.None, DamageType.Physical, 100, _random, true, EnemySkills.CrushingBlow)
                    },
                    "BOSS FIGHT: The Orc Warlord slams his massive axe into the ground!"
                )
            };

            return new StoryLevel(
                "Orc Stronghold",
                "A heavily fortified orc camp guards the pass toward the dark woods.",
                rounds
            );
        }

        private StoryLevel CreateLevel4()
        {
            var rounds = new List<Round>
            {
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Shadow Stalker", 103, 74, 10, 26, 20, WeaknessType.Magical, DamageType.Physical, 46, _random, false, EnemySkills.Ambush),
                        new Enemy("Shadow Stalker", 103, 74, 10, 26, 20, WeaknessType.Magical, DamageType.Physical, 46, _random, false, EnemySkills.Ambush)
                    },
                    "Two dark silhouettes drop silently from the trees to ambush you!"
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Shadow Stalker", 103, 74, 10, 26, 20, WeaknessType.Magical, DamageType.Physical, 46, _random, false, EnemySkills.Ambush),
                        new Enemy("Shadow Wraith", 90, 12, 76, 16, 38, WeaknessType.Physical, DamageType.Magical, 42, _random, false, EnemySkills.FearCurse)
                    },
                    "A chilling whisper fills the mist as a Shadow Wraith drifts toward you."
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Shadow Knight", 197, 78, 70, 32, 28, WeaknessType.None, DamageType.Physical, 120, _random, true, EnemySkills.EclipseStrike)
                    },
                    "BOSS FIGHT: The Shadow Knight draws a cursed blade at the edge of the forest!"
                )
            };

            return new StoryLevel(
                "Shadow Forest",
                "Sunlight barely reaches the floor of this cursed forest. Stay alert.",
                rounds
            );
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
                    "The gates of the Abyss open. Elite guards and dark sorcerers stand in your way."
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Abyssal Guard", 136, 76, 10, 32, 24, WeaknessType.Magical, DamageType.Physical, 55, _random, false, EnemySkills.IronStrike),
                        new Enemy("Abyssal Guard", 136, 76, 10, 32, 24, WeaknessType.Magical, DamageType.Physical, 55, _random, false, EnemySkills.IronStrike)
                    },
                    "Two armored Abyssal Guards lock shields to defend the throne room!"
                ),
                new Round(
                    new List<Enemy>
                    {
                        new Enemy("Abyssal Overlord", 267, 66, 80, 36, 32, WeaknessType.None, DamageType.Magical, 140, _random, true, EnemySkills.Cataclysm)
                    },
                    "FINAL BOSS: The Abyssal Overlord awakens. The fate of the realm rests on this battle!"
                )
            };

            return new StoryLevel(
                "The Abyss",
                "You have reached the heart of darkness. Defeat the Abyssal Overlord to end the curse.",
                rounds
            );
        }
    }
}