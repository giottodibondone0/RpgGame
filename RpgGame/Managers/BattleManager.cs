using System;
using System.Collections.Generic;
using RpgGame.Models;
using RpgGame.Story;
using RpgGame.UI;

namespace RpgGame.Managers
{
    public class BattleManager
    {
        public bool StartBattle(Hero hero, Round round)
        {
            List<Enemy> enemies = round.Enemies;

            while (hero.IsAlive() && round.HasAliveEnemies())
            {
                GameRenderer.ShowBattleStatus(hero, enemies);

                // 1. دور البطل
                HeroTurn(hero, enemies);

                // 2. ندي XP وبوشنز عن أي وحش مات
                CheckRewards(hero, enemies);

                // لو كل الوحوش ماتوا نخرج من المعركة فوراً
                if (!round.HasAliveEnemies())
                {
                    break;
                }

                // 3. دور الوحوش الأحياء
                EnemiesTurn(hero, enemies);

                GameRenderer.WaitForKey();
            }

            return hero.IsAlive();
        }

        private void HeroTurn(Hero hero, List<Enemy> enemies)
        {
            bool turnFinished = false;

            while (!turnFinished)
            {
                GameRenderer.ShowActionMenu();
                int choice = ReadNumber(1, 3);

                if (choice == 1)
                {
                    // هجوم عادي
                    Enemy target = ChooseAliveEnemy(enemies);
                    int hpBefore = target.Hp;
                    hero.BasicAttack(target);
                    int damage = hpBefore - target.Hp;

                    GameRenderer.ShowMessage($"\n{hero.Name} attacked {target.Name} for {damage} damage!");
                    turnFinished = true;
                }
                else if (choice == 2)
                {
                    // استخدام مهارة
                    turnFinished = HandleSkill(hero, enemies);
                }
                else if (choice == 3)
                {
                    // استخدام بوشن
                    turnFinished = HandlePotion(hero);
                }
            }
        }

        private bool HandleSkill(Hero hero, List<Enemy> enemies)
        {
            GameRenderer.ShowSkillsMenu(hero);
            int choice = ReadNumber(0, hero.Skills.Count);

            if (choice == 0)
            {
                return false; // رجوع للقائمة
            }

            int skillIndex = choice - 1;
            HeroSkill skill = hero.Skills[skillIndex];
            List<Character> targets = new List<Character>();

            if (skill.TargetType == TargetType.Single)
            {
                Enemy target = ChooseAliveEnemy(enemies);
                targets.Add(target);
            }
            else if (skill.TargetType == TargetType.All)
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    if (enemies[i].IsAlive())
                    {
                        targets.Add(enemies[i]);
                    }
                }
            }

            bool success = hero.UseSkill(skillIndex, targets);

            if (success)
            {
                GameRenderer.ShowMessage($"\n{hero.Name} used {skill.Name}!");
                return true;
            }
            else
            {
                GameRenderer.ShowMessage("\nCannot use this skill (not enough Mana or HP is already full).");
                return false;
            }
        }

        private bool HandlePotion(Hero hero)
        {
            GameRenderer.ShowPotionsMenu(hero);
            int choice = ReadNumber(0, 2);

            if (choice == 0)
            {
                return false;
            }

            PotionType type;
            if (choice == 1)
            {
                type = PotionType.Health;
            }
            else
            {
                type = PotionType.Mana;
            }

            bool success = hero.UsePotion(type);

            if (success)
            {
                GameRenderer.ShowMessage($"\nUsed {type} Potion!");
                return true;
            }
            else
            {
                GameRenderer.ShowMessage("\nCannot use potion (none left or bar is already full).");
                return false;
            }
        }

        private void CheckRewards(Hero hero, List<Enemy> enemies)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];

                if (!enemy.IsAlive() && !enemy.RewardsGranted)
                {
                    enemy.RewardsGranted = true;

                    int levelsUp = hero.GainXp(enemy.XpReward);
                    GameRenderer.ShowMessage($"{enemy.Name} defeated! Gained {enemy.XpReward} XP.");

                    if (levelsUp > 0)
                    {
                        GameRenderer.ShowMessage($"LEVEL UP! You are now Level {hero.HeroLevel}!");
                    }

                    PotionType drop = enemy.RollPotionDrop();
                    if (drop != PotionType.None)
                    {
                        bool added = hero.AddPotion(drop);
                        if (added)
                        {
                            GameRenderer.ShowMessage($"Found a {drop} Potion!");
                        }
                        else
                        {
                            GameRenderer.ShowMessage($"Found a {drop} Potion, but your bag is full.");
                        }
                    }
                }
            }
        }

        private void EnemiesTurn(Hero hero, List<Enemy> enemies)
        {
            GameRenderer.ShowMessage("\n--- Enemies Turn ---");

            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];

                if (enemy.IsAlive() && hero.IsAlive())
                {
                    int hpBefore = hero.Hp;
                    enemy.TakeTurn(hero, enemies);
                    int damage = hpBefore - hero.Hp;

                    if (damage > 0)
                    {
                        GameRenderer.ShowMessage($"{enemy.Name} dealt {damage} damage to {hero.Name}!");
                    }
                    else
                    {
                        GameRenderer.ShowMessage($"{enemy.Name} used a support/heal skill!");
                    }
                }
            }
        }

        private Enemy ChooseAliveEnemy(List<Enemy> enemies)
        {
            while (true)
            {
                Console.Write("Choose enemy number: ");
                int choice = ReadNumber(1, enemies.Count);
                Enemy selected = enemies[choice - 1];

                if (selected.IsAlive())
                {
                    return selected;
                }

                GameRenderer.ShowMessage("This enemy is already dead! Choose another one.");
            }
        }

        public static int ReadNumber(int min, int max)
        {
            while (true)
            {
                string? input = Console.ReadLine();
                int number;

                if (int.TryParse(input, out number) && number >= min && number <= max)
                {
                    return number;
                }

                Console.Write($"Invalid input. Enter a number between {min} and {max}: ");
            }
        }
    }
}