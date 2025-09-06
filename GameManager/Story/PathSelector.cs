using System;
using System.Collections.Generic;

namespace labb1cloud25.GameManager.Story
{
    public static class PathSelector
    {
        // Returns -1 for invalid or already-cleared
        public static int PromptForAvailablePath(string playerName, IReadOnlySet<int> cleared, string[] choices)
        {   
            Console.WriteLine($"\nWhere will your journey take you, {playerName}?\n");

            for (int i = 0; i < choices.Length; i++)
            {
                int num = i + 1;
                if (cleared.Contains(num))
                    continue;
                Console.WriteLine(choices[i]);
                
            }

            Console.Write("\nChoose your path (1-3): ");
            string? input = Console.ReadLine();
            if (input is not ("1" or "2" or "3"))
            {
                Console.WriteLine("The fates are unclear...");
                Thread.Sleep(250);
                Console.Clear();
                return -1;  
            }

            int choiceNum = int.Parse(input);
            if (cleared.Contains(choiceNum))
            {
                Console.WriteLine("That path has already been cleared.");
                Thread.Sleep(400);
                Console.Clear();
                return -1;
            }
            Console.Clear();
            return choiceNum;
        }
    }
}