using System;
using System.Collections.Generic;
using System.Linq;

namespace labb1cloud25.GameManager.Story;

public static class AdventureResources
{
    public static string IntroText =>
        "The wind howls across the ancient ruins...\n"
        + "Shadows stir beneath the broken stones, and whispers of forgotten battles linger in the air.\n"
        + "You awaken with nothing but a rusted blade at your side, and a strange mark burned into your arm.\n\n"
        + "They say these lands are cursed—crawling with goblins, beasts, and darker things that hunger for the unwary.\n"
        + "Few who enter return alive.\n\n"
        + "But your journey has just begun...";

    public static readonly string[] Choices =
    {
        "1) Venture into the dark forest.",
        "2) Explore the ancient ruins.",
        "3) Head towards the distant mountains.",
    };

    public static string PathName(int n) => n switch
    {
        1 => "Forest",
        2 => "Ruins",
        3 => "Mountains",
        _ => "Unknown",
    };

    public static string PathTitle(int n) => n switch
    {
        1 => "Dark Forest",
        2 => "Ancient Ruins",
        3 => "Distant Mountains",
        _ => "Unknown",
    };

    public static string PathSubtitle(int n) => n switch
    {
        1 => "Shadows of the Forest",
        2 => "Echoes of the Empire",
        3 => "Cry of the Peaks",
        _ => "Into the Unknown",
    };

    public static string PathIntro(int n) => n switch
    {
        1 => "The forest looms ahead, its twisted trees clawing at the sky.\n"
           + "The air grows thick, every step muffled by layers of moss.\n"
           + "Eyes glimmer in the shadows... and then you hear it—\n"
           + "a guttural snarl as a Cyclop leaps from the underbrush, dagger in hand!\n\n"
           + "Prepare for battle against the Cyclop Scout!",
        2 => "The ruins rise from the earth like jagged teeth, remnants of an empire long forgotten.\n"
           + "You step over broken pillars and cracked mosaics that whisper of old gods.\n"
           + "Suddenly, the ground trembles. From beneath the rubble, a Skeletal Warrior drags itself free,\n"
           + "its hollow eyes burning with unnatural light!\n\n"
           + "Prepare for battle against the Skeletal Warrior!",
        3 => "The mountains pierce the clouds, their peaks sharp as blades.\n"
           + "Cold winds whip around you, carrying the distant cry of something not quite human.\n"
           + "As you climb, snow crunching underfoot, a shadow swoops down from the cliffs—\n"
           + "a feral Harpy screeches, talons extended!\n\n"
           + "Prepare for battle against the Harpy!",
        _ => "You venture forth...",
    };

    public static string PostBattle(int n) => n switch
    {
        1 => "The Cyclop’s dagger clatters to the mossy ground. Among the leaves you find a crude map\n"
           + "scratched on bark, pointing deeper into the cursed lands. The forest grows quiet—for now.",
        2 => "The skeleton crumbles into dust. Beneath the shattered mosaic lies a tarnished emblem of the old empire.\n"
           + "A faint warmth hums within it, as if remembering your touch.",
        3 => "The harpy shrieks one last time and falls to the snow. Caught in her nest,\n"
           + "you find a silver feather that glints like moonlight—light as thought, sharp as truth.",
        _ => "You catch your breath and press on.",
    };

    public static string ClearedSummary(IReadOnlyCollection<int> cleared) =>
        cleared.Count == 0 ? "" : $"Cleared so far: {string.Join(", ", cleared.OrderBy(i => i).Select(PathName))}";

    public static void WriteLineColored(string text, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = prev;
    }
}