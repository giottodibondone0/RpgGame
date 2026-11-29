using System;
using System.Collections.Generic;
using RpgGame.Models;
using RpgGame.Story;

namespace RpgGame.UI
{
    public static class GameRenderer
    {
        public static void ShowMessage(string message)
        {
            if (message.Contains("LEVEL UP"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else if (message.Contains("defeated") || message.Contains("Found") || message.Contains("Cleared"))
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else if (message.Contains("dealt") || message.Contains("Cannot") || message.Contains("dead"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else if (message.Contains("attacked") || message.Contains("used"))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (message.Contains("Enemies Turn"))
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
            }

            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WaitForKey()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }

        public static void ShowHeroSelection()
        {
            Console.Clear();
            AsciiArt.ShowGameTitle();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n+----------------------------------------------------+");
            Console.WriteLine("|                  CHOOSE YOUR HERO                  |");
            Console.WriteLine("+----------------------------------------------------+");
            Console.ResetColor();

            Console.WriteLine("|  1. Knight   - Balanced Physical                   |");
            Console.WriteLine("|  2. Archer   - High Physical Damage                |");
            Console.WriteLine("|  3. Mage     - High Magical Damage                 |");
            Console.WriteLine("|  4. Assassin - Very High Damage, Low HP            |");
            Console.WriteLine("|  5. Healer   - Magical + Healing                   |");
            Console.WriteLine("|  6. Tank     - Very High HP & Defense              |");
            Console.WriteLine("+----------------------------------------------------+");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nEnter your choice (1-6): ");
            Console.ResetColor();
        }

        public static void ShowLevelIntro(StoryLevel level)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("+====================================================+");
            Console.WriteLine($"   LEVEL: {level.LevelName}");
            Console.WriteLine("+====================================================+");
            Console.ResetColor();

            Console.WriteLine($"\n{level.Dialogue}");
            WaitForKey();
        }

        public static void ShowRoundIntro(int roundNumber, Round round)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"==================  ROUND {roundNumber}  ==================");
            Console.ResetColor();

            Console.WriteLine($"\n{round.RoundDialoge}");
            WaitForKey();
        }

        public static void ShowBattleStatus(Hero hero, List<Enemy> enemies)
        {
            Console.Clear();

            // ====== جزء البطل ======
            string[] heroArt = AsciiArt.GetHeroArt(hero.Name);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+====================================================+");
            Console.ResetColor();

            // السطر 0: اسم البطل والليفل
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(heroArt[0]);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  HERO: {hero.Name} (Lv.{hero.HeroLevel} | XP: {hero.Xp})");

            // السطر 1: شريط الـ HP
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(heroArt[1]);
            Console.ResetColor();
            Console.Write("  HP:   ");
            DrawBar(hero.Hp, hero.MaxHp, 15, GetHpColor(hero.Hp, hero.MaxHp));
            Console.WriteLine($" {hero.Hp}/{hero.MaxHp}");

            // السطر 2: شريط الـ Mana
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(heroArt[2]);
            Console.ResetColor();
            Console.Write("  Mana: ");
            DrawBar(hero.Mana, hero.MaxMana, 15, ConsoleColor.Blue);
            Console.WriteLine($" {hero.Mana}/{hero.MaxMana}");

            // السطر 3: البوشنز
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(heroArt[3]);
            Console.ResetColor();
            Console.WriteLine($"  Potions: Health ({hero.HealthPotions}) | Mana ({hero.ManaPotions})");

            // السطر 4: تكملة الرسمة
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(heroArt[4]);
            Console.WriteLine("+====================================================+");
            Console.ResetColor();

            // ====== جزء الوحوش ======
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  ENEMIES:");
            Console.ResetColor();

            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy e = enemies[i];

                if (e.IsAlive())
                {
                    string[] enemyArt = AsciiArt.GetEnemyArt(e.Name, e.IsBoss);
                    ConsoleColor artColor = e.IsBoss ? ConsoleColor.DarkRed : ConsoleColor.Red;

                    Console.ForegroundColor = artColor;
                    Console.Write(enemyArt[0]);
                    Console.ForegroundColor = ConsoleColor.White;
                    if (e.IsBoss)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"  [{i + 1}] {e.Name} [BOSS]");
                    }
                    else
                    {
                        Console.WriteLine($"  [{i + 1}] {e.Name}");
                    }

                    Console.ForegroundColor = artColor;
                    Console.Write(enemyArt[1]);
                    Console.ResetColor();
                    Console.Write("  HP: ");
                    DrawBar(e.Hp, e.MaxHp, 12, GetHpColor(e.Hp, e.MaxHp));
                    Console.WriteLine($" {e.Hp}/{e.MaxHp}");

                    Console.ForegroundColor = artColor;
                    Console.Write(enemyArt[2]);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine($"  Weakness: {e.Weakness}");

                    Console.ForegroundColor = artColor;
                    Console.WriteLine(enemyArt[3]);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"  [{i + 1}] {e.Name} - [DEFEATED]");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+====================================================+");
            Console.ResetColor();
        }

        public static void ShowActionMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Choose your action:");
            Console.ResetColor();
            Console.WriteLine("  [1] Basic Attack");
            Console.WriteLine("  [2] Use Skill");
            Console.WriteLine("  [3] Use Potion");
            Console.Write("Choice: ");
        }

        public static void ShowSkillsMenu(Hero hero)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nChoose a skill:");
            Console.ResetColor();

            for (int i = 0; i < hero.Skills.Count; i++)
            {
                HeroSkill skill = hero.Skills[i];
                Console.WriteLine($"  [{i + 1}] {skill.Name} (Mana: {skill.ManaCost} | Target: {skill.TargetType})");
            }
            Console.WriteLine("  [0] Back");
            Console.Write("Choice: ");
        }

        public static void ShowPotionsMenu(Hero hero)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nChoose a potion:");
            Console.ResetColor();
            Console.WriteLine($"  [1] Health Potion (Have: {hero.HealthPotions})");
            Console.WriteLine($"  [2] Mana Potion   (Have: {hero.ManaPotions})");
            Console.WriteLine("  [0] Back");
            Console.Write("Choice: ");
        }

        public static void ShowVictory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("+====================================================+");
            Console.WriteLine("|             CONGRATULATIONS! YOU WON!              |");
            Console.WriteLine("+====================================================+");
            Console.ResetColor();
            WaitForKey();
        }

        public static void ShowGameOver()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("+====================================================+");
            Console.WriteLine("|                     GAME OVER                      |");
            Console.WriteLine("+====================================================+");
            Console.ResetColor();
            WaitForKey();
        }

        // دالة بسيطة بترسم شريط الدم والمانا بـ for loop
        private static void DrawBar(int current, int max, int length, ConsoleColor color)
        {
            if (current < 0) current = 0;
            if (max <= 0) max = 1;

            int filled = (current * length) / max;
            if (filled > length) filled = length;

            Console.Write("[");

            Console.ForegroundColor = color;
            for (int i = 0; i < filled; i++)
            {
                Console.Write("#");
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int i = filled; i < length; i++)
            {
                Console.Write("-");
            }

            Console.ResetColor();
            Console.Write("]");
        }

        // لون شريط الدم بيتغير حسب نسبته (أخضر -> أصفر -> أحمر)
        private static ConsoleColor GetHpColor(int hp, int maxHp)
        {
            double ratio = (double)hp / maxHp;

            if (ratio > 0.5)
            {
                return ConsoleColor.Green;
            }
            else if (ratio > 0.25)
            {
                return ConsoleColor.Yellow;
            }
            else
            {
                return ConsoleColor.Red;
            }
        }
    }
}