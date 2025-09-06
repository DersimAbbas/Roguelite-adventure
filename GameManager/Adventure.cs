using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using Figgle.Fonts;
using labb1cloud25.GameManager.Combat;
using labb1cloud25.GameManager.Story;
using labb1cloud25.Heroes;
using labb1cloud25.Villians;

namespace labb1cloud25.GameManager;

public class Adventure
{
    private readonly HashSet<int> _cleared = new();
    private int _chapterIndex = 2;
    private double _difficultyMultiplier = 1.0;

    public static string AdventureChapterOne()
    {
        Console.ForegroundColor = ConsoleColor.Green;

        string chapterTitle = "Chapter 1: The Beginning";
        Console.Write(FiggleFonts.Slant.Render(chapterTitle));
        Thread.Sleep(40);
        Console.WriteLine("\n");

        Narrator.PrintSlow(AdventureResources.IntroText, 30);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("\nTraveler, what is your name?: ");
        Console.ResetColor();
        string? playerName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(playerName))
            playerName = "Nameless";

        Console.Write("\nSo it is written... ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(playerName);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(", marked by fate, steps into the unknown.");
        Console.WriteLine("The path ahead is treacherous, yet destiny calls your name.\n");
        Console.ResetColor();

        // Ensure no accidental key presses skip the next prompt
        while (Console.KeyAvailable)
            Console.ReadKey(intercept: true);

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Press any key to begin your journey...");
        Console.ResetColor();
        Console.ReadKey(intercept: true);

        return playerName!;
    }

    public void RunExplorationLoop(Hero hero)
    {
        bool keepPlaying = true;

        while (keepPlaying && !hero.IsDead)
        {
            while (_cleared.Count < 3 && !hero.IsDead)
            {
                // Clean start for the path menu
                Console.Clear();

                // Flush any buffered keys from previous screens/battles
                while (Console.KeyAvailable)
                    Console.ReadKey(intercept: true);

                int choiceNum = PathSelector.PromptForAvailablePath(
                    hero.Name,
                    _cleared,
                    AdventureResources.Choices
                );
                if (choiceNum == -1)
                    continue;

                // Render a fresh path banner every time (BannerRenderer also clears)
                _chapterIndex = BannerRenderer.RenderPathBanner(
                    choiceNum,
                    _cleared,
                    _chapterIndex,
                    _difficultyMultiplier
                );

                Narrator.PrintSlow(AdventureResources.PathIntro(choiceNum), 30);
                switch (choiceNum)
                {
                    case 1:
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine(AsciiArt.Cyclops);
                        Console.ResetColor();
                        break;
                    case 2:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.WriteLine(AsciiArt.SkeletalWarrior);
                        Console.ResetColor();
                        break;
                    case 3:
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine(AsciiArt.Harpy);
                        Console.ResetColor();
                        break;
                }

                Console.WriteLine("\nPress any key to continue to battle...");

                // Ignore any key spam before we actually wait
                while (Console.KeyAvailable)
                    Console.ReadKey(intercept: true);

                Console.ReadKey(intercept: true);
                Console.Clear();
                Thread.Sleep(30);

                var enemy = EnemyFactors.CreateForChoice(choiceNum, _difficultyMultiplier);
                bool victory = BattleManager.StartBattle(hero, enemy, potions: 2);

                if (!victory)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine(AsciiArt.GrimReaper);
                    Console.WriteLine("\nYour journey ends—for now.");
                    Console.ResetColor();
                    keepPlaying = false;
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Narrator.PrintSlow("\n" + AdventureResources.PostBattle(choiceNum) + "\n", 20);
                Console.ResetColor();

                _cleared.Add(choiceNum);

                Console.WriteLine("\nPress any key to continue...");
                while (Console.KeyAvailable)
                    Console.ReadKey(intercept: true);
                Console.ReadKey(intercept: true);
                Console.Clear();
                Thread.Sleep(30);
            }

            if (keepPlaying && !hero.IsDead && _cleared.Count == 3)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(FiggleFonts.Ogre.Render("VORKATH"));
                Console.WriteLine(AsciiArt.Vorkath);
                Console.ResetColor();

                Console.WriteLine("The air freezes as Vorkath the Blue Dragon descends...");
                Console.WriteLine("Press any key to face the boss!");
                while (Console.KeyAvailable)
                    Console.ReadKey(intercept: true);
                Console.ReadKey(true);

                var boss = EnemyFactors.CreateBossVorkath(_difficultyMultiplier);
                bool bossWin = BattleManager.StartBattle(hero, boss, potions: 3);

                if (!bossWin)
                {
                    keepPlaying = false;
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine(AsciiArt.GrimReaper);
                    Console.WriteLine("\nYour journey ends—for now.");
                    Console.ReadKey();
                    Console.ResetColor();
                    break;
                }
            }

            if (!keepPlaying || hero.IsDead)
                break;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(FiggleFonts.Standard.Render("Chapter Complete"));
            Console.ResetColor();

            Console.WriteLine($"Tier cleared at x{_difficultyMultiplier:0.#} difficulty!");
            Console.WriteLine(
                "Press R to replay this chapter at DOUBLE difficulty, or Q to exit to menu."
            );
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.R)
            {
                _cleared.Clear();
                _difficultyMultiplier *= 2.0;
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(
                    $"\nThe curse deepens... Enemies grow stronger (x{_difficultyMultiplier:0.#})."
                );
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                while (Console.KeyAvailable)
                    Console.ReadKey(intercept: true);
                Console.ReadKey(true);
                Console.Clear();
                Thread.Sleep(30);
            }
            else
            {
                keepPlaying = false;
            }
        }
    }
}
