using System;

namespace RpgGame.UI
{
    public static class AsciiArt
    {
        public static void ShowGameTitle()
        {
            string[] logo = new string[]
            {
                @"     _       ____      _      _   _   _____   _   _   ___      _     ",
                @"    / \     / ___|    / \    | \ | | |_   _| | | | | |_ _|    / \    ",
                @"   / _ \   | |       / _ \   |  \| |   | |   | |_| |  | |    / _ \   ",
                @"  / ___ \  | |___   / ___ \  | |\  |   | |   |  _  |  | |   / ___ \  ",
                @" /_/   \_\  \____| /_/   \_\ |_| \_|   |_|   |_| |_| |___| /_/   \_\ "
            };

            string rule = new string('=', 69);

            Ui.Center(rule, ConsoleColor.DarkYellow);
            Ui.CenterBlock(logo, ConsoleColor.Yellow);
            Ui.Center(rule, ConsoleColor.DarkYellow);
            Ui.Center("-- A Text RPG Adventure --", ConsoleColor.DarkGray);
        }

        public static string[] GetHeroArt(string heroName)
        {
            if (heroName == "Knight")
            {
                return new string[]
                {
                    @"      ,^.       ",
                    @"     (o_o)  /|  ",
                    @"    /|[#]|=/ |  ",
                    @"     /   \      ",
                    @"    _/   \_     "
                };
            }
            else if (heroName == "Archer")
            {
                return new string[]
                {
                    @"      _^_       ",
                    @"     (o_o)  |\  ",
                    @"    /|   |--|-> ",
                    @"     /   \  |/  ",
                    @"    _/   \_     "
                };
            }
            else if (heroName == "Mage")
            {
                return new string[]
                {
                    @"      /^\       ",
                    @"     (o_o)  *   ",
                    @"    /|~~~|--|   ",
                    @"     /   \  |   ",
                    @"    _/   \_ |   "
                };
            }
            else if (heroName == "Assassin")
            {
                return new string[]
                {
                    @"      ___       ",
                    @"     (-_-)      ",
                    @"    >/| |\<     ",
                    @"     /   \      ",
                    @"    _/   \_     "
                };
            }
            else if (heroName == "Healer")
            {
                return new string[]
                {
                    @"      _+_       ",
                    @"     (^_^)  +   ",
                    @"    /| + |--|   ",
                    @"     /   \  |   ",
                    @"    _/   \_     "
                };
            }
            else
            {
                // Tank
                return new string[]
                {
                    @"     [===]      ",
                    @"     (o_o) [##] ",
                    @"    /|[=]|=[##] ",
                    @"     /   \ [##] ",
                    @"    _/   \_     "
                };
            }
        }

        public static string[] GetEnemyArt(string enemyName, bool isBoss)
        {
            if (isBoss)
            {
                return new string[]
                {
                    @"    \  ^  /     ",
                    @"    ( >_< )     ",
                    @"   /|=[X]=|\    ",
                    @"     /   \      "
                };
            }
            else if (enemyName.Contains("Goblin"))
            {
                return new string[]
                {
                    @"     \   /      ",
                    @"     (o_o)      ",
                    @"    /|   |\     ",
                    @"     /   \      "
                };
            }
            else if (enemyName.Contains("Skeleton"))
            {
                return new string[]
                {
                    @"      ___       ",
                    @"     (x_x)      ",
                    @"    --| |--     ",
                    @"     /   \      "
                };
            }
            else if (enemyName.Contains("Orc"))
            {
                return new string[]
                {
                    @"     \___/      ",
                    @"     (> <)      ",
                    @"   /|[===]|\    ",
                    @"    _/   \_     "
                };
            }
            else if (enemyName.Contains("Shadow"))
            {
                return new string[]
                {
                    @"      .o.       ",
                    @"     ( . )      ",
                    @"    / ~~~ \     ",
                    @"     ~ ~ ~      "
                };
            }
            else
            {
                // Abyssal
                return new string[]
                {
                    @"     /\ /\      ",
                    @"    ( *_* )     ",
                    @"    /|###|\     ",
                    @"     /   \      "
                };
            }
        }
    }
}