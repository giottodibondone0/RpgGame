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
            Console.WriteLine(message);
        }

        public static void WaitForKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void ShowHeroSelection()
        {
            Console.Clear();
            Console.WriteLine("===============================");
            Console.WriteLine("       CHOOSE YOUR HERO        ");
            Console.WriteLine("===============================");
            Console.WriteLine("1. Knight   (Balanced Physical)");
            Console.WriteLine("2. Archer   (High Physical Damage)");
            Console.WriteLine("3. Mage     (High Magical Damage)");
            Console.WriteLine("4. Assassin (Very High Damage, Low HP)");
            Console.WriteLine("5. Healer   (Magical + Healing)");
            Console.WriteLine("6. Tank     (Very High HP & Defense)");
            Console.WriteLine("===============================");
            Console.Write("Enter your choice (1-6): ");
        }

        public static void ShowLevelIntro(StoryLevel level)
        {
            Console.Clear();
            Console.WriteLine("===============================");
            Console.WriteLine($"LEVEL: {level.LevelName}");
            Console.WriteLine("===============================");
            Console.WriteLine(level.Dialogue);
            WaitForKey();
        }

        public static void ShowRoundIntro(int roundNumber, Round round)
        {
            Console.Clear();
            Console.WriteLine($"--- Round {roundNumber} ---");
            Console.WriteLine(round.RoundDialoge);
            WaitForKey();
        }

        public static void ShowBattleStatus(Hero hero, List<Enemy> enemies)
        {
            Console.Clear();
            Console.WriteLine("===============================");
            Console.WriteLine($"HERO: {hero.Name} (Lv.{hero.HeroLevel} | XP: {hero.Xp})");
            Console.WriteLine($"HP: {hero.Hp}/{hero.MaxHp} | Mana: {hero.Mana}/{hero.MaxMana}");
            Console.WriteLine($"Potions -> Health: {hero.HealthPotions} | Mana: {hero.ManaPotions}");
            Console.WriteLine("===============================");
            Console.WriteLine("ENEMIES:");

            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy e = enemies[i];
                if (e.IsAlive())
                {
                    Console.WriteLine($"{i + 1}. {e.Name} - HP: {e.Hp}/{e.MaxHp} (Weakness: {e.Weakness})");
                }
                else
                {
                    Console.WriteLine($"{i + 1}. {e.Name} - [DEAD]");
                }
            }

            Console.WriteLine("===============================");
        }

        public static void ShowActionMenu()
        {
            Console.WriteLine("Choose your action:");
            Console.WriteLine("1. Basic Attack");
            Console.WriteLine("2. Use Skill");
            Console.WriteLine("3. Use Potion");
            Console.Write("Choice: ");
        }

        public static void ShowSkillsMenu(Hero hero)
        {
            Console.WriteLine("\nChoose a skill:");
            for (int i = 0; i < hero.Skills.Count; i++)
            {
                HeroSkill skill = hero.Skills[i];
                Console.WriteLine($"{i + 1}. {skill.Name} (Mana: {skill.ManaCost})");
            }
            Console.WriteLine("0. Back");
            Console.Write("Choice: ");
        }

        public static void ShowPotionsMenu(Hero hero)
        {
            Console.WriteLine("\nChoose a potion:");
            Console.WriteLine($"1. Health Potion (Have: {hero.HealthPotions})");
            Console.WriteLine($"2. Mana Potion   (Have: {hero.ManaPotions})");
            Console.WriteLine("0. Back");
            Console.Write("Choice: ");
        }

        public static void ShowVictory()
        {
            Console.Clear();
            Console.WriteLine("===============================");
            Console.WriteLine("   CONGRATULATIONS! YOU WON!   ");
            Console.WriteLine("===============================");
        }

        public static void ShowGameOver()
        {
            Console.Clear();
            Console.WriteLine("===============================");
            Console.WriteLine("          GAME OVER            ");
            Console.WriteLine("===============================");
        }
    }
}