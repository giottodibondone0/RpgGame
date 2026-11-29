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

            Hero hero = ChooseHero();

            Levels levelsCreator = new Levels(random);
            List<StoryLevel> levels = levelsCreator.CreateAllLevels();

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
                        return;
                    }

                    // استرجاع 25% من الدم والمانا بعد كل راوند (تقدر تغير النسبة لو قواعدكم مختلفة)
                    hero.Recover(0.25);
                    GameRenderer.ShowMessage("\nRound Cleared! Recovered 25% HP and Mana.");
                    GameRenderer.WaitForKey();
                }
            }

            GameRenderer.ShowVictory();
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