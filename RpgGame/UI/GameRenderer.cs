using RpgGame.Heroes;
using RpgGame.Models;
using RpgGame.Story;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace RpgGame.UI
{
    public static class GameRenderer
    {
        private const int BattleTotalWidth = BattleCardWidth * 2 + 6;
        // ================= شاشات القصة والنهاية =================

        private const int StoryWidth = 84;
        private const int StoryInner = StoryWidth - 4;
        private const int RoundWidth = 64;
        private const int RoundInner = RoundWidth - 4;
        private const int EndWidth = 64;
        private const int EndInner = EndWidth - 4;

        private static readonly string[] VictoryBanner =
        {
    @"__     _____ ____ _____ ___  ______   __",
    @"\ \   / /_ _/ ___|_   _/ _ \|  _ \ \ / /",
    @" \ \ / / | | |     | || | | | |_) \ V /",
    @"  \ V /  | | |___  | || |_| |  _ < | |",
    @"   \_/  |___\____| |_| \___/|_| \_\|_|"
};

        private static readonly string[] GameOverBanner =
        {
    @"  ____    _    __  __ _____    _____     _______ ____",
    @" / ___|  / \  |  \/  | ____|  / _ \ \   / / ____|  _ \",
    @"| |  _  / _ \ | |\/| |  _|   | | | \ \ / /|  _| | |_) |",
    @"| |_| |/ ___ \| |  | | |___  | |_| |\ V / | |___|  _ <",
    @" \____/_/   \_\_|  |_|_____|  \___/  \_/  |_____|_| \_\"
};

        // ---------- مقدمة القصة ----------
        public static void ShowLevelIntro(StoryLevel level)
        {
            Console.Clear();
            Ui.Blank();

            // رسمة وحش القصة (بتتحدد من اسمها: Goblin / Skeleton / Orc / Shadow، وغير كده Abyssal)
            Ui.CenterBlock(AsciiArt.GetEnemyArt(level.LevelName, false), ConsoleColor.Red);
            Ui.Blank();

            var content = new List<UiLine>
    {
        new UiLine(),
        new UiLine().Add(CenterText(Spaced(level.LevelName.ToUpper()), StoryInner), ConsoleColor.Yellow),
        new UiLine(),
        Ui.Divider(),
        new UiLine()
    };

            foreach (string line in WrapDialogue(level.Dialogue, StoryInner - 4))
            {
                content.Add(new UiLine().Add(CenterText(line, StoryInner), ConsoleColor.White));
            }

            content.Add(new UiLine());

            PrintCentered(Ui.Frame(content, StoryWidth, "NEW STORY", ConsoleColor.Yellow, ConsoleColor.Yellow));
            WaitForKey();
        }

        // ---------- مقدمة الراوند ----------
        public static void ShowRoundIntro(int roundNumber, Round round)
        {
            Console.Clear();
            Ui.Blank(4);

            // الراوند التالت هو راوند البوص
            bool isBoss = roundNumber == 3;
            ConsoleColor color = isBoss ? ConsoleColor.Red : ConsoleColor.Magenta;
            string title = isBoss ? "B O S S   R O U N D" : $"R O U N D   {roundNumber}";

            var content = new List<UiLine>
    {
        new UiLine(),
        new UiLine().Add(CenterText(title, RoundInner), color),
        new UiLine(),
        Ui.Divider(),
        new UiLine()
    };

            foreach (string line in WrapDialogue(round.RoundDialoge, RoundInner - 4))
            {
                content.Add(new UiLine().Add(CenterText(line, RoundInner), ConsoleColor.White));
            }

            content.Add(new UiLine());

            PrintCentered(Ui.Frame(content, RoundWidth, "", color, color));
            WaitForKey();
        }

        // ---------- الفوز ----------
        public static void ShowVictory()
        {
            Console.Clear();
            Ui.Blank(2);
            Ui.CenterBlock(VictoryBanner, ConsoleColor.Yellow);
            Ui.Blank();

            var content = new List<UiLine>
    {
        new UiLine(),
        new UiLine().Add(CenterText("CONGRATULATIONS!", EndInner), ConsoleColor.Green),
        new UiLine(),
        new UiLine().Add(CenterText("Every trial is behind you.", EndInner), ConsoleColor.White),
        new UiLine().Add(CenterText("The kingdom is safe once more.", EndInner), ConsoleColor.White),
        new UiLine(),
        new UiLine().Add(CenterText("* * *   YOU WON   * * *", EndInner), ConsoleColor.Yellow),
        new UiLine()
    };

            PrintCentered(Ui.Frame(content, EndWidth, "", ConsoleColor.Green, ConsoleColor.Green));
            WaitForKey();
        }

        // ---------- الخسارة ----------
        public static void ShowGameOver()
        {
            Console.Clear();
            Ui.Blank(2);
            Ui.CenterBlock(GameOverBanner, ConsoleColor.Red);
            Ui.Blank();

            var content = new List<UiLine>
    {
        new UiLine(),
        new UiLine().Add(CenterText("You have fallen...", EndInner), ConsoleColor.Red),
        new UiLine(),
        new UiLine().Add(CenterText("But a true hero never stays down.", EndInner), ConsoleColor.White),
        new UiLine().Add(CenterText("Your journey begins again from the start.", EndInner), ConsoleColor.DarkGray),
        new UiLine()
    };

            PrintCentered(Ui.Frame(content, EndWidth, "", ConsoleColor.Red, ConsoleColor.Red));
            WaitForKey();
        }

        // ---------- أدوات مساعدة ----------

        // "GOBLIN CAMP" -> "G O B L I N   C A M P"
        private static string Spaced(string text)
        {
            return string.Join(" ", text.ToCharArray());
        }

        // يقسم الدايالوج لأسطر (كل سطر جديد في النص فقرة، وبينهم سطر فاضي)
        private static List<string> WrapDialogue(string text, int width)
        {
            var result = new List<string>();

            foreach (string paragraph in (text ?? "").Split('\n'))
            {
                string p = paragraph.Trim();
                if (p.Length == 0)
                    continue;

                if (result.Count > 0)
                    result.Add("");

                result.AddRange(Ui.WrapText(p, width));
            }

            return result;
        }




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

            // كل سطر بيتزاح لنفس بداية الكروت
            string indent = Ui.Spaces(Ui.Margin(BattleTotalWidth) + 2);
            foreach (string line in message.Split('\n'))
            {
                Console.WriteLine(indent + line);
            }

            Console.ResetColor();
        }

        // ================= شريط المهارات (كروت صغيرة تحت الوحوش) =================

        private const int SkillCardWidth = 16;   // 3 كروت + مسافتين = 52 (نفس عرض عمود الوحوش)
        private const int SkillCardGap = 2;

        private static readonly string[] IconFire = { "   )   ", "  ( )  ", " (_*_) " };
        private static readonly string[] IconLightning = { @" /\/\  ", @"  \/\/ ", @" /\/\  " };
        private static readonly string[] IconMeteor = { @" \  .  ", @"  \(@) ", @"   ' ' " };
        private static readonly string[] IconSword = { "   ^   ", "  -|-  ", "   |   " };
        private static readonly string[] IconArrows = { @" \ \ \ ", "  v v v", " . . . " };
        private static readonly string[] IconShield = { " _____ ", "|  +  |", @" \___/ " };
        private static readonly string[] IconHeal = { "   +   ", " +++++ ", "   +   " };
        private static readonly string[] IconMagic = { "  .*.  ", " *(O)* ", "  '*'  " };
        private static readonly string[] IconMagicAll = { "*  *  *", " * * * ", "*  *  *" };

        private static List<UiLine> BuildSkillBar(Hero hero)
        {
            var bar = new List<UiLine>();
            if (hero.Skills.Count == 0)
                return bar;

            var cards = new List<List<UiLine>>();

            for (int i = 0; i < hero.Skills.Count; i++)
            {
                HeroSkill skill = hero.Skills[i];
                bool canAfford = hero.Mana >= skill.ManaCost;
                ConsoleColor color = canAfford ? GetSkillColor(skill) : ConsoleColor.DarkGray;

                // جوه الكارت: الرسمة + تكلفة المانا
                var content = new List<UiLine>();
                foreach (string iconLine in GetSkillIcon(skill))
                {
                    content.Add(new UiLine().Add(CenterText(iconLine, 12), color));
                }
                content.Add(new UiLine().Add(CenterText($"Mana {skill.ManaCost}", 12),
                    canAfford ? Ui.ManaColor : ConsoleColor.Red));

                List<UiLine> card = Ui.Frame(content, SkillCardWidth, $"[{i + 1}]", color, color);

                // اسم المهارة تحت الكارت (سطرين بحد أقصى)
                List<string> nameLines = Ui.WrapText(skill.Name, SkillCardWidth);
                for (int n = 0; n < 2; n++)
                {
                    string text = n < nameLines.Count ? nameLines[n] : "";
                    card.Add(new UiLine().Add(CenterText(text, SkillCardWidth),
                        canAfford ? ConsoleColor.White : ConsoleColor.DarkGray));
                }

                cards.Add(card);
            }

            // نلزق الكروت جنب بعض صف صف
            int rows = cards[0].Count;
            for (int r = 0; r < rows; r++)
            {
                var line = new UiLine();
                for (int c = 0; c < cards.Count; c++)
                {
                    if (c > 0)
                        line.Add(new string(' ', SkillCardGap));
                    line.Add(cards[c][r]);
                }
                bar.Add(line);
            }

            return bar;
        }

        // الرسمة بتتحدد باسم المهارة، ولو الاسم مش معروف بتتحدد بنوعها
        private static string[] GetSkillIcon(HeroSkill skill)
        {
            string name = skill.Name.ToLower();
            if (name.Contains("fire")) return IconFire;
            if (name.Contains("lightning")) return IconLightning;
            if (name.Contains("meteor")) return IconMeteor;

            if (skill.TargetType == TargetType.Self) return IconHeal;
            if (skill.PowerFromDefense) return IconShield;

            bool hitsAll = skill.TargetType.ToString() == "All";

            if (skill.DamageType == DamageType.Magical)
                return hitsAll ? IconMagicAll : IconMagic;

            return hitsAll ? IconArrows : IconSword;
        }

        // شفاء أخضر، فيزيكال أصفر، سحري بنفسجي (نفس ألوان الـ stats)
        private static ConsoleColor GetSkillColor(HeroSkill skill)
        {
            if (skill.TargetType == TargetType.Self)
                return ConsoleColor.Green;

            return skill.DamageType == DamageType.Physical ? ConsoleColor.Yellow : ConsoleColor.Magenta;
        }

        private static string CenterText(string text, int width)
        {
            if (text.Length >= width)
                return text.Substring(0, width);

            int left = (width - text.Length) / 2;
            return (new string(' ', left) + text).PadRight(width);
        }

        public static void WaitForKey()
        {
            Ui.Blank();
            Ui.Center("Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey();
        }

        public static void ShowHeroSelection()
        {
            Console.Clear();
            AsciiArt.ShowGameTitle();
            Ui.Blank();
            Ui.Center("CHOOSE YOUR HERO", ConsoleColor.Cyan);
            Ui.Blank();

            Ui.PrintColumns(new List<List<UiLine>>
            {
                BuildHeroCard(1, new Knight(), "Balanced warrior", ConsoleColor.Cyan),
                BuildHeroCard(2, new Archer(), "Ranged physical damage", ConsoleColor.Green),
                BuildHeroCard(3, new Mage(), "Magical burst damage", ConsoleColor.Magenta)
            }, 3);

            Ui.PrintColumns(new List<List<UiLine>>
            {
                BuildHeroCard(4, new Assassin(), "Huge damage, fragile", ConsoleColor.Yellow),
                BuildHeroCard(5, new Healer(), "Magic and self healing", ConsoleColor.White),
                BuildHeroCard(6, new Tank(), "Huge HP and defense", ConsoleColor.DarkYellow)
            }, 3);

            Ui.Blank();
            Ui.Prompt("Choose your hero (1-6):");
        }

        // كارت بطل واحد. الأرقام بتتقرا من البطل نفسه، فمستحيل تختلف عن اللعبة.
        private static List<UiLine> BuildHeroCard(int number, Hero hero, string description, ConsoleColor color)
        {
            var content = new List<UiLine>();

            foreach (string artLine in AsciiArt.GetHeroArt(hero.Name))
            {
                content.Add(new UiLine().Add("      " + artLine, color));
            }

            content.Add(new UiLine());
            content.Add(new UiLine().Add(description, ConsoleColor.Gray));
            content.Add(new UiLine()
                .Add("HP ", ConsoleColor.DarkGray)
                .Add(hero.MaxHp.ToString(), ConsoleColor.Green)
                .Add("     Mana ", ConsoleColor.DarkGray)
                .Add(hero.MaxMana.ToString(), Ui.ManaColor));
            content.Add(new UiLine()
                .Add("Atk ", ConsoleColor.DarkGray)
                .Add($"P{hero.PhysicalAttack} M{hero.MagicalAttack}", ConsoleColor.White)
                .Add("     Def ", ConsoleColor.DarkGray)
                .Add($"P{hero.PhysicalDefense} M{hero.MagicalDefense}", ConsoleColor.White));

            return Ui.Frame(content, 34, $"[{number}] {hero.Name.ToUpper()}", color, color);
        }

        


        


        // ================= شاشة القتال =================

        private const int BattleCardWidth = 52;
        private const int BattleBarLength = 20;
        private static readonly string ArtPad = new string(' ', 16);

        public static void ShowBattleStatus(Hero hero, List<Enemy> enemies)
        {
            Console.Clear();

            // البطل على الشمال + كروت المهارات تحته
            List<UiLine> heroColumn = BuildBattleHeroCard(hero);

            if (hero.Skills.Count > 0)
            {
                heroColumn.Add(new UiLine().Fit(BattleCardWidth));

                foreach (UiLine line in BuildSkillBar(hero))
                {
                    // Fit بيضمن إن كل سطر عرضه 52 بالظبط، عشان عمود الوحوش يفضل متحاذي
                    heroColumn.Add(line.Fit(BattleCardWidth));
                }
            }

            // الوحوش على اليمين (كارت تحت كارت)
            var enemyColumn = new List<UiLine>();
            for (int i = 0; i < enemies.Count; i++)
            {
                enemyColumn.AddRange(BuildBattleEnemyCard(i + 1, enemies[i]));
            }

            Ui.PrintColumns(new List<List<UiLine>> { heroColumn, enemyColumn }, 6);
            Ui.Blank();
        }

        private static List<UiLine> BuildBattleHeroCard(Hero hero)
        {
            ConsoleColor color = GetHeroColor(hero.Name);
            var content = new List<UiLine>();

            foreach (string artLine in AsciiArt.GetHeroArt(hero.Name))
            {
                content.Add(new UiLine().Add(ArtPad + artLine, color));
            }

            content.Add(Ui.Divider());
            content.Add(BarLine("HP", hero.Hp, hero.MaxHp, Ui.HpColor(hero.Hp, hero.MaxHp)));
            content.Add(BarLine("Mana", hero.Mana, hero.MaxMana, Ui.ManaColor));
            content.Add(BarLine("XP", hero.Xp % 100, 100, ConsoleColor.Yellow));
            content.Add(new UiLine());
            content.Add(StatLine("ATK", hero.PhysicalAttack, hero.MagicalAttack));
            content.Add(StatLine("DEF", hero.PhysicalDefense, hero.MagicalDefense));
            content.Add(new UiLine());
            content.Add(new UiLine()
                .Add("Potions ", ConsoleColor.DarkGray)
                .Add($"Health x{hero.HealthPotions}", ConsoleColor.Green)
                .Add("   ")
                .Add($"Mana x{hero.ManaPotions}", Ui.ManaColor));

            return Ui.Frame(content, BattleCardWidth,
                $"{hero.Name.ToUpper()}  Lv.{hero.HeroLevel}", color, color);
        }

        private static List<UiLine> BuildBattleEnemyCard(int number, Enemy e)
        {
            var content = new List<UiLine>();

            // وحش مات: كارت صغير رمادي (الرقم بيفضل ثابت عشان اختيار الهدف)
            if (!e.IsAlive())
            {
                content.Add(new UiLine().Add("DEFEATED", ConsoleColor.DarkGray));
                return Ui.Frame(content, BattleCardWidth, $"[{number}] {e.Name.ToUpper()}",
                    ConsoleColor.DarkGray, ConsoleColor.DarkGray);
            }

            foreach (string artLine in AsciiArt.GetEnemyArt(e.Name, e.IsBoss))
            {
                content.Add(new UiLine().Add(ArtPad + artLine, ConsoleColor.Red));
            }

            string weakness = e.Weakness.ToString();
            ConsoleColor weakColor =
                weakness == "Physical" ? ConsoleColor.Yellow :
                weakness == "Magical" ? ConsoleColor.Magenta :
                ConsoleColor.DarkGray;

            content.Add(Ui.Divider());
            content.Add(BarLine("HP", e.Hp, e.MaxHp, Ui.HpColor(e.Hp, e.MaxHp)));
            content.Add(new UiLine()
                .Add("WEAK  ", ConsoleColor.DarkGray)
                .Add(weakness, weakColor));
            content.Add(StatLine("ATK", e.PhysicalAttack, e.MagicalAttack));
            content.Add(StatLine("DEF", e.PhysicalDefense, e.MagicalDefense));

            string title = e.IsBoss
                ? $"[{number}] {e.Name.ToUpper()}  * BOSS *"
                : $"[{number}] {e.Name.ToUpper()}";

            return Ui.Frame(content, BattleCardWidth, title,
                e.IsBoss ? ConsoleColor.Yellow : ConsoleColor.Red,
                e.IsBoss ? ConsoleColor.Yellow : ConsoleColor.White);
        }

        // سطر شريط: HP     ████████░░░░  80/120
        private static UiLine BarLine(string label, int current, int max, ConsoleColor color)
        {
            return new UiLine()
                .Add(label.PadRight(6), ConsoleColor.DarkGray)
                .Add(Ui.Bar(current, max, BattleBarLength, color))
                .Add($" {current,3}/{max}", ConsoleColor.White);
        }

        // سطر هجوم/دفاع: فيزيكال أصفر وسحري بنفسجي (نفس ألوان الـ Weakness)
        private static UiLine StatLine(string label, int phys, int mag)
        {
            return new UiLine()
                .Add(label.PadRight(6), ConsoleColor.DarkGray)
                .Add("Phys ", ConsoleColor.DarkGray)
                .Add(phys.ToString().PadLeft(3), ConsoleColor.Yellow)
                .Add("    Mag ", ConsoleColor.DarkGray)
                .Add(mag.ToString().PadLeft(3), ConsoleColor.Magenta);
        }

        // نفس ألوان شاشة اختيار البطل
        private static ConsoleColor GetHeroColor(string heroName)
        {
            switch (heroName)
            {
                case "Knight": return ConsoleColor.Cyan;
                case "Archer": return ConsoleColor.Green;
                case "Mage": return ConsoleColor.Magenta;
                case "Assassin": return ConsoleColor.Yellow;
                case "Healer": return ConsoleColor.White;
                default: return ConsoleColor.DarkYellow; // Tank
            }
        }

        public static void ShowActionMenu()
        {
            var content = new List<UiLine>
    {
        new UiLine()
            .Add("[1] ", ConsoleColor.Yellow)
            .Add("Basic Attack", ConsoleColor.White)
            .Add("  (free)", ConsoleColor.DarkGray)
            .Add("          ")
            .Add("[2] ", ConsoleColor.Yellow)
            .Add("Use Skill", ConsoleColor.White)
            .Add("  (costs Mana)", ConsoleColor.DarkGray)
            .Add("          ")
            .Add("[3] ", ConsoleColor.Yellow)
            .Add("Use Potion", ConsoleColor.White)
    };

            PrintCentered(Ui.Frame(content, BattleTotalWidth, "YOUR TURN",
                ConsoleColor.Yellow, ConsoleColor.Yellow));
            Ui.Prompt("Choice:");
        }
        private static void PrintCentered(List<UiLine> frame)
        {
            Ui.PrintColumns(new List<List<UiLine>> { frame }, 0);
        }

        public static void ShowSkillsMenu(Hero hero)
        {
            var content = new List<UiLine>();

            for (int i = 0; i < hero.Skills.Count; i++)
            {
                HeroSkill skill = hero.Skills[i];
                bool canAfford = hero.Mana >= skill.ManaCost;

                string effect;
                ConsoleColor effectColor;

                if (skill.TargetType == TargetType.Self)
                {
                    effect = $"Heal {skill.HealPercent * 100:0}% HP";
                    effectColor = ConsoleColor.Green;
                }
                else
                {
                    string mult = skill.Multiplier.ToString("0.##", CultureInfo.InvariantCulture);
                    effect = $"{skill.DamageType} x{mult}";
                    effectColor = skill.DamageType == DamageType.Physical
                        ? ConsoleColor.Yellow
                        : ConsoleColor.Magenta;
                }

                content.Add(new UiLine()
                    .Add($"[{i + 1}] ", ConsoleColor.Yellow)
                    .Add(skill.Name.PadRight(20), canAfford ? ConsoleColor.White : ConsoleColor.DarkGray)
                    .Add($"Mana {skill.ManaCost,2}", canAfford ? Ui.ManaColor : ConsoleColor.Red)
                    .Add("    ")
                    .Add(skill.TargetType.ToString().PadRight(8), ConsoleColor.DarkGray)
                    .Add(effect, canAfford ? effectColor : ConsoleColor.DarkGray));
            }

            content.Add(new UiLine().Add("[0] Back", ConsoleColor.DarkGray));

            PrintCentered(Ui.Frame(content, BattleTotalWidth, "SKILLS",
                ConsoleColor.Cyan, ConsoleColor.Cyan));
            Ui.Prompt("Choice:");
        }

        public static void ShowPotionsMenu(Hero hero)
        {
            var content = new List<UiLine>
    {
        PotionRow(1, "Health Potion", hero.HealthPotions, "Restores HP", ConsoleColor.Green),
        PotionRow(2, "Mana Potion", hero.ManaPotions, "Restores Mana", Ui.ManaColor),
        new UiLine().Add("[0] Back", ConsoleColor.DarkGray)
    };

            PrintCentered(Ui.Frame(content, BattleTotalWidth, "POTIONS",
                ConsoleColor.Green, ConsoleColor.Green));
            Ui.Prompt("Choice:");
        }
        private static UiLine PotionRow(int number, string name, int count, string effect, ConsoleColor color)
        {
            bool have = count > 0;

            return new UiLine()
                .Add($"[{number}] ", ConsoleColor.Yellow)
                .Add(name.PadRight(16), have ? ConsoleColor.White : ConsoleColor.DarkGray)
                .Add($"x{count}/{Hero.MaxPotions}", have ? color : ConsoleColor.Red)
                .Add("    ")
                .Add(effect, ConsoleColor.DarkGray);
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