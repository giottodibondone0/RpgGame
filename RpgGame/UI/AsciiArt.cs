using System;

namespace RpgGame.UI
{
    public static class AsciiArt
    {
        public static void ShowGameTitle()
        {
            Console.Title = "Acanthia";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=====================================================================");
            Console.WriteLine(@"     _       ____      _      _   _   _____   _   _   ___      _     ");
            Console.WriteLine(@"    / \     / ___|    / \    | \ | | |_   _| | | | | |_ _|    / \    ");
            Console.WriteLine(@"   / _ \   | |       / _ \   |  \| |   | |   | |_| |  | |    / _ \   ");
            Console.WriteLine(@"  / ___ \  | |___   / ___ \  | |\  |   | |   |  _  |  | |   / ___ \  ");
            Console.WriteLine(@" /_/   \_\  \____| /_/   \_\ |_| \_|   |_|   |_| |_| |___| /_/   \_\ ");
            Console.WriteLine("=====================================================================");
            Console.ResetColor();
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