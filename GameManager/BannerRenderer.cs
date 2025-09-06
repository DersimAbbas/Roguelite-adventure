using System;
using System.Collections.Generic;
using Figgle.Fonts;
using labb1cloud25.GameManager.Story;

namespace labb1cloud25.GameManager;

public static class BannerRenderer
{
    // Returns the next chapter index (current + 1)
    public static int RenderPathBanner(
        int choiceNum,
        IReadOnlyCollection<int> cleared,
        int chapterIndex,
        double difficultyMultiplier
    )
    {
        // Always start banners on a fresh screen
        Console.Clear();
        Console.SetCursorPosition(0, 0);
        Thread.Sleep(10);

        string pathName = AdventureResources.PathTitle(choiceNum);
        string subtitle = AdventureResources.PathSubtitle(choiceNum);
        string clearedSummary = AdventureResources.ClearedSummary(cleared);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(FiggleFonts.Ogre.Render(pathName.ToUpper()));
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine(
            $"Chapter {chapterIndex} — {subtitle} (Difficulty x{difficultyMultiplier:0.#})"
        );
        if (!string.IsNullOrEmpty(clearedSummary))
            Console.WriteLine(clearedSummary);
        Console.ResetColor();

        return chapterIndex + 1;
    }

    public static void DrawHudBox(string heroLine, string enemyLine)
    {
        // Tune this to match the inner spacing of your border
        const int innerWidth = 44;

        // Border pieces (taken from your sample; symmetrical top/bottom)
        string top1 = "__| |" + new string('_', innerWidth) + "| |__";
        string top2 = "(__   " + new string('_', innerWidth) + "   __)";
        string midL = "   | |";
        string midR = "| |";
        string bot1 = "__| |" + new string('_', innerWidth) + "| |__";
        string bot2 = "(__   " + new string('_', innerWidth) + "   __)";

        // Render
        Console.WriteLine();
        Console.WriteLine(top1);
        Console.WriteLine(top2);

        // Helper local to render one content line inside the border with optional color
        static void LineWithContent(
            string left,
            string content,
            string right,
            int width,
            ConsoleColor? color = null
        )
        {
            string text = content.Length > width ? content[..width] : content.PadRight(width, ' ');
            Console.Write(left);
            var old = Console.ForegroundColor;
            if (color.HasValue)
                Console.ForegroundColor = color.Value;
            Console.Write(text);
            Console.ForegroundColor = old;
            Console.WriteLine(right);
        }

        // Empty padding rows
        void Empty() => Console.WriteLine($"{midL}{new string(' ', innerWidth)}{midR}");

        Empty();
        LineWithContent(midL, heroLine, midR, innerWidth, ConsoleColor.Cyan);
        Empty();
        LineWithContent(midL, enemyLine, midR, innerWidth, ConsoleColor.DarkYellow);
        Empty();
        Empty();

        Console.WriteLine(bot1);
        Console.WriteLine(bot2);
        Console.WriteLine($"{midL}{new string(' ', innerWidth)}{midR}");
        Console.WriteLine();
    }
}
