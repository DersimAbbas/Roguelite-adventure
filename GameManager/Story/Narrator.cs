using System;
using System.Threading;

namespace labb1cloud25.GameManager.Story
{
    public static class Narrator
    {
        public static void PrintSlow(string text, int delayMs)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delayMs);
            }
            Console.WriteLine();
        }
    }
}
