using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.UI
{
    // سطر ملوّن: عدة أجزاء نص، وكل جزء له لونه
    public class UiLine
    {
        private readonly List<KeyValuePair<string, ConsoleColor>> _parts =
            new List<KeyValuePair<string, ConsoleColor>>();

        public int Length { get; private set; }

        public UiLine Add(string text, ConsoleColor color = ConsoleColor.Gray)
        {
            if (string.IsNullOrEmpty(text))
                return this;

            _parts.Add(new KeyValuePair<string, ConsoleColor>(text, color));
            Length += text.Length;
            return this;
        }

        public UiLine Add(UiLine other)
        {
            foreach (var part in other._parts)
            {
                Add(part.Key, part.Value);
            }
            return this;
        }

        // يرجّع سطر جديد طوله width بالظبط: يقص الزيادة أو يكمّل بمسافات
        public UiLine Fit(int width)
        {
            var result = new UiLine();
            int remaining = width;

            foreach (var part in _parts)
            {
                if (remaining <= 0)
                    break;

                string text = part.Key.Length > remaining
                    ? part.Key.Substring(0, remaining)
                    : part.Key;

                result.Add(text, part.Value);
                remaining -= text.Length;
            }

            if (remaining > 0)
                result.Add(new string(' ', remaining));

            return result;
        }

        public void Write()
        {
            foreach (var part in _parts)
            {
                Console.ForegroundColor = part.Value;
                Console.Write(part.Key);
            }
            Console.ResetColor();
        }
    }

    // أدوات الرسم المشتركة. أي شاشة بتستخدمها بدل ما تحسب المسافات بنفسها.
    public static class Ui
    {
        // العرض التقريبي للتصميم (بالحروف). لازم النافذة تكون أعرض منه.
        public const int Width = 112;

        // لو الرموز ظهرت علامات استفهام، خليها false وهيرسم بحروف عادية
        public static bool UseUnicode = true;

        public const ConsoleColor ManaColor = ConsoleColor.Cyan;

        // رموز الرسم في مكان واحد
        public static string Horizontal => UseUnicode ? "─" : "-";
        public static string Vertical => UseUnicode ? "│" : "|";
        public static string TopLeft => UseUnicode ? "┌" : "+";
        public static string TopRight => UseUnicode ? "┐" : "+";
        public static string BottomLeft => UseUnicode ? "└" : "+";
        public static string BottomRight => UseUnicode ? "┘" : "+";
        public static string FullBlock => UseUnicode ? "█" : "#";
        public static string EmptyBlock => UseUnicode ? "░" : "-";

        // ================= الإعداد =================

        public static void Init()
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            Console.Title = "Acanthia";
            TryResizeWindow();
        }

        private static void TryResizeWindow()
        {
            try
            {
                if (!OperatingSystem.IsWindows())
                    return;

                // نكبّر النافذة بس، ما نصغّرهاش
                int width = Math.Max(Console.WindowWidth,
                    Math.Min(Width + 8, Console.LargestWindowWidth));
                int height = Math.Max(Console.WindowHeight,
                    Math.Min(46, Console.LargestWindowHeight));

                if (Console.BufferWidth < width)
                    Console.BufferWidth = width;
                if (Console.BufferHeight < height)
                    Console.BufferHeight = height;

                Console.SetWindowSize(width, height);
            }
            catch (Exception)
            {
                // ويندوز تيرمينال ممكن يرفض تغيير الحجم. عادي: كبّر النافذة بإيدك (F11)
            }
        }

        // ================= التوسيط =================

        // المسافة اللي قبل محتوى عرضه contentWidth عشان يبقى في نص الشاشة
        public static int Margin(int contentWidth)
        {
            int windowWidth;
            try
            {
                windowWidth = Console.WindowWidth;
            }
            catch (Exception)
            {
                windowWidth = Width;
            }

            return Math.Max(0, (windowWidth - contentWidth) / 2);
        }

        public static string Spaces(int count)
        {
            return new string(' ', Math.Max(0, count));
        }

        public static string Repeat(string text, int count)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < count; i++)
                sb.Append(text);
            return sb.ToString();
        }

        public static void Blank(int count = 1)
        {
            for (int i = 0; i < count; i++)
                Console.WriteLine();
        }

        // سطر نص واحد في نص الشاشة
        public static void Center(string text, ConsoleColor color = ConsoleColor.Gray)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(Spaces(Margin(text.Length)) + text);
            Console.ResetColor();
        }

        // مجموعة أسطر في النص، متحاذية مع بعض (مناسب للرسمات)
        public static void CenterBlock(string[] lines, ConsoleColor color = ConsoleColor.Gray)
        {
            int widest = 0;
            foreach (string line in lines)
                widest = Math.Max(widest, line.Length);

            string pad = Spaces(Margin(widest));

            Console.ForegroundColor = color;
            foreach (string line in lines)
                Console.WriteLine(pad + line);
            Console.ResetColor();
        }

        // سطر ملوّن في النص
        public static void CenterLine(UiLine line)
        {
            Console.Write(Spaces(Margin(line.Length)));
            line.Write();
            Console.WriteLine();
        }

        // سؤال في النص، والمؤشر بيفضل بعده (من غير سطر جديد)
        public static void Prompt(string text, ConsoleColor color = ConsoleColor.Yellow)
        {
            Console.Write(Spaces(Margin(text.Length + 1)));
            Console.ForegroundColor = color;
            Console.Write(text + " ");
            Console.ResetColor();
        }

        // يقسم نص طويل لأسطر مش أطول من maxWidth
        public static List<string> WrapText(string text, int maxWidth)
        {
            var lines = new List<string>();
            var current = new StringBuilder();

            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (current.Length > 0 && current.Length + 1 + word.Length > maxWidth)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                }

                if (current.Length > 0)
                    current.Append(' ');

                current.Append(word);
            }

            if (current.Length > 0)
                lines.Add(current.ToString());

            return lines;
        }

        // ================= أشرطة وألوان =================

        public static UiLine Bar(int current, int max, int length, ConsoleColor color)
        {
            if (max <= 0) max = 1;
            if (current < 0) current = 0;
            if (current > max) current = max;

            int filled = current * length / max;

            // لو لسه فيه دم بس الشريط هيطلع فاضي، نخلّي خانة واحدة على الأقل
            if (current > 0 && filled == 0)
                filled = 1;

            return new UiLine()
                .Add(Repeat(FullBlock, filled), color)
                .Add(Repeat(EmptyBlock, length - filled), ConsoleColor.DarkGray);
        }

        public static ConsoleColor HpColor(int hp, int maxHp)
        {
            double ratio = maxHp <= 0 ? 0 : (double)hp / maxHp;

            if (ratio > 0.5) return ConsoleColor.Green;
            if (ratio > 0.25) return ConsoleColor.Yellow;
            return ConsoleColor.Red;
        }

        // ================= الإطارات والأعمدة =================

        // خط فاصل جوه الإطار (الإطار بيقصه على عرضه)
        public static UiLine Divider()
        {
            return new UiLine().Add(Repeat(Horizontal, 200), ConsoleColor.DarkGray);
        }

        // يلف المحتوى بإطار عرضه width. كل الأسطر اللي بترجع طولها width بالظبط.
        public static List<UiLine> Frame(List<UiLine> content, int width, string title,
            ConsoleColor borderColor, ConsoleColor titleColor = ConsoleColor.White)
        {
            var lines = new List<UiLine>();
            int inner = width - 4;

            string label = string.IsNullOrEmpty(title) ? "" : " " + title + " ";
            if (label.Length > width - 4)
                label = label.Substring(0, width - 4);

            var top = new UiLine();
            top.Add(TopLeft + Horizontal, borderColor);
            top.Add(label, titleColor);
            top.Add(Repeat(Horizontal, width - 3 - label.Length) + TopRight, borderColor);
            lines.Add(top);

            foreach (UiLine line in content)
            {
                var row = new UiLine();
                row.Add(Vertical, borderColor);
                row.Add(" ");
                row.Add(line.Fit(inner));
                row.Add(" ");
                row.Add(Vertical, borderColor);
                lines.Add(row);
            }

            var bottom = new UiLine();
            bottom.Add(BottomLeft + Repeat(Horizontal, width - 2) + BottomRight, borderColor);
            lines.Add(bottom);

            return lines;
        }

        // يطبع أكتر من عمود جنب بعض، والمجموعة كلها في نص الشاشة
        public static void PrintColumns(List<List<UiLine>> columns, int gap = 2)
        {
            int rows = 0;
            var widths = new List<int>();

            foreach (var column in columns)
            {
                rows = Math.Max(rows, column.Count);
                widths.Add(column.Count > 0 ? column[0].Length : 0);
            }

            int total = gap * (columns.Count - 1);
            foreach (int w in widths)
                total += w;

            string margin = Spaces(Margin(total));
            string gapText = Spaces(gap);

            for (int row = 0; row < rows; row++)
            {
                Console.Write(margin);

                for (int c = 0; c < columns.Count; c++)
                {
                    if (c > 0)
                        Console.Write(gapText);

                    if (row < columns[c].Count)
                        columns[c][row].Write();
                    else
                        Console.Write(Spaces(widths[c]));
                }

                Console.WriteLine();
            }
        }
    }
}