using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.GameManager;

public static class Colors
{
    public const string Reset = "\u001b[0m";
    public const string Red = "\u001b[31m";
    public const string Purple = "\u001b[35m";
    public const string BrightWhite = "\u001b[97m";
    public const string Gray = "\u001b[37m";

    private static string Colorize(string text, string color) => color + text + Reset;

    public static string Warning(string text) => Colorize(text, Red);

    public static string Arcane(string text) => Colorize(text, Purple);

    public static string Highlight(string text) => Colorize(text, BrightWhite);

    public static string Flavor(string text) => Colorize(text, Gray);
}
