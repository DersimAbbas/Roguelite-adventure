namespace labb1cloud25.Villians;

public static class EnemyFactors
{
    private static readonly Random _rng = new();

    private static int Roll(int baseVal, int spread) => baseVal + _rng.Next(-spread, spread + 1);

    private static int Scale(int value, double mult) => Math.Max(1, (int)Math.Round(value * mult));

    public static Enemy CreateForChoice(int choice, double difficultyMultiplier = 1.0)
    {
        return choice switch
        {
            1 => new Enemy(
                "Cyclop Scout",
                Scale(Roll(32, 4), difficultyMultiplier),
                Scale(Roll(10, 2), difficultyMultiplier),
                Scale(Roll(2, 1), difficultyMultiplier),
                "Sneaky Stab"
            ),
            2 => new Enemy(
                "Skeletal Warrior",
                Scale(Roll(42, 5), difficultyMultiplier),
                Scale(Roll(12, 2), difficultyMultiplier),
                Scale(Roll(3, 1), difficultyMultiplier),
                "Bone Smash"
            ),
            3 => new Enemy(
                "Harpy",
                Scale(Roll(36, 4), difficultyMultiplier),
                Scale(Roll(11, 2), difficultyMultiplier),
                Scale(Roll(2, 1), difficultyMultiplier),
                "Piercing Screech"
            ),
            _ => new Enemy(
                "Lost Slime",
                Scale(28, difficultyMultiplier),
                Scale(8, difficultyMultiplier),
                Scale(1, difficultyMultiplier),
                "Acid Drip"
            ),
        };
    }
    public static Enemy CreateBossVorkath(double difficultyMultiplier = 1.0)
    {
        // Big HP, high attack, solid defense. Scales with difficulty.
        int hp = Scale(Roll(120, 12), difficultyMultiplier);
        int atk = Scale(Roll(18, 3), difficultyMultiplier);
        int def = Scale(Roll(5, 2), difficultyMultiplier);
        return new Enemy("Vorkath the Blue Dragon", hp, atk, def, "Dragonfire");
    }
}
