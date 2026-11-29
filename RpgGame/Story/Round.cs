using RpgGame.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Story
{
    public class Round
    {
        public List<Enemy> Enemies { get; }
        public string RoundDialoge { get; }
        public Round(List<Enemy> enemies, string roundDialoge)
        {
            Enemies = enemies;
            RoundDialoge = roundDialoge;
        }

       public bool HasAliveEnemies()
        {
            if (Enemies == null)
            {
                return false;
            }
            foreach (var item in Enemies)
            {
                if(item.IsAlive())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
