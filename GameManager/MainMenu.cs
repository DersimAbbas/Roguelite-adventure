using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Figgle.Fonts;
using labb1cloud25.GameManager.Story;
using labb1cloud25.Heroes;

namespace labb1cloud25.GameManager;

public class MainMenu
{
    public string Title { get; set; } = "Epic Adventure";
    public string Description { get; set; } = "Embark on an epic quest!";
    public int DifficultyLevel { get; set; } = 1;

    public MainMenu(string title, string description, int difficultyLevel)
    {
        Title = title;
        Description = description;
        DifficultyLevel = difficultyLevel;
    }

    public static bool Start()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(FiggleFonts.Ogre.Render("Roguelite Adventure"));

        foreach (char c in "Welcome To super hard Adventure Game!")
        {
            Console.Write(c);
            Thread.Sleep(40);
            // Discard any keys pressed during animation
            while (Console.KeyAvailable)
                Console.ReadKey(intercept: true);
        }

        Console.WriteLine();

        foreach (char c in "are you ready to begin?")
        {
            Console.Write(c);
            Thread.Sleep(40);
            while (Console.KeyAvailable)
                Console.ReadKey(intercept: true);
        }

        bool deciding = true;

        while (deciding)
        {
            Console.WriteLine();
            foreach (char c in "Press Y to start or N to exit: ")
            {
                Console.Write(c);
                Thread.Sleep(20);
                
                while (Console.KeyAvailable)
                    Console.ReadKey(intercept: true);
            }

            Console.WriteLine();
            Thread.Sleep(50);

           
            while (Console.KeyAvailable)
                Console.ReadKey(intercept: true);

            ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
            switch (keyInfo.Key)
            {
                case ConsoleKey.Y:
                    Console.WriteLine("\r\nStarting the game...");
                    Thread.Sleep(300);
                    Console.Clear();
                    CharacterSelection();
                    deciding = false;
                    return deciding;

                case ConsoleKey.N:
                    Console.WriteLine("\r\nExiting the game. Goodbye!");
                    Thread.Sleep(30);
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("\r\nInvalid choice. Please press Y or N.");
                    Thread.Sleep(10);
                    Console.Clear();
                    break;
            }
        }
        return false;
    }

    public static bool CharacterSelection()
    {
        while (true)
        {
            Console.WriteLine("Choose your class:");
            Console.WriteLine("1) Warrior");
            Console.WriteLine("2) Mage");
            Console.WriteLine("3) Rogue");
            Console.Write("\r\nSelect an option (1-3): ");

            ConsoleKeyInfo classChoice = Console.ReadKey(true);

            HeroClass selectedClass = classChoice.Key switch
            {
                ConsoleKey.D1 or ConsoleKey.NumPad1 => HeroClass.Warrior,
                ConsoleKey.D2 or ConsoleKey.NumPad2 => HeroClass.Mage,
                ConsoleKey.D3 or ConsoleKey.NumPad3 => HeroClass.Rogue,
                _ => 0,
            };

            if (selectedClass == 0)
            {
                Console.WriteLine("\r\nInvalid choice. Please select 1, 2, or 3.");
                Thread.Sleep(500);
                Console.Clear();
                continue;
            }

            Console.WriteLine($"\r\nYou have chosen the {selectedClass} class!");
            Console.WriteLine("Starting the game...");
            Thread.Sleep(300);
            Console.Clear();

            string playerName = Adventure.AdventureChapterOne();

            Hero hero = HeroFactory.Create(selectedClass, playerName);

            var adventure = new Adventure();

            Console.Clear();
            adventure.RunExplorationLoop(hero);

            return true;
        }
    }

    public void Exit()
    {
        Console.WriteLine($"You have failed the adventure: {Title}. Better luck next time!");
    }
}
