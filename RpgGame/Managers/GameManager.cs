using System;
using System.Collections.Generic;
using RpgGame.Heroes;
using RpgGame.Models;
using RpgGame.Story;
using RpgGame.UI;

namespace RpgGame.Managers
{
    public class GameManager
    {
        public void StartGame()
        {
            Random random = new Random();
            BattleManager battleManager = new BattleManager();

            while (true)
            {
                Hero hero = ChooseHero();
                Levels levelsCreator = new Levels(random);
                List<StoryLevel> levels = levelsCreator.CreateAllLevels();
                bool isGameOver = false;

                for (int i = 0; i < levels.Count; i++)
                {
                    StoryLevel level = levels[i];
                    GameRenderer.ShowLevelIntro(level);

                    for (int j = 0; j < level.Rounds.Count; j++)
                    {
                        Round round = level.Rounds[j];
                        GameRenderer.ShowRoundIntro(j + 1, round);

                        bool wonRound = battleManager.StartBattle(hero, round);
                        if (!wonRound)
                        {
                            GameRenderer.ShowGameOver();
                            isGameOver = true;
                            break;
                        }

                        // استرجاع 40% بين الراوندات العادية
                        if (j < level.Rounds.Count - 1)
                        {
                            hero.Recover(0.40);
                            GameRenderer.ShowMessage("\nRound Cleared! Recovered 40% HP and Mana.");
                            GameRenderer.WaitForKey();
                        }
                    }

                    if (isGameOver)
                        break;

                    // استرجاع 100% بعد هزيمة البوص
                    hero.Recover(1.0);
                    GameRenderer.ShowMessage("\nBoss Defeated! Full HP and Mana restored (100%)!");
                    GameRenderer.WaitForKey();
                }

                if (!isGameOver)
                {
                    GameRenderer.ShowVictory();
                    break;
                }
            }
        }

        private Hero ChooseHero()
        {
            GameRenderer.ShowHeroSelection();
            int choice = BattleManager.ReadNumber(1, 6);
            if (choice == 1) return new Knight();
            if (choice == 2) return new Archer();
            if (choice == 3) return new Mage();
            if (choice == 4) return new Assassin();
            if (choice == 5) return new Healer();
            return new Tank();
        }
    }
}