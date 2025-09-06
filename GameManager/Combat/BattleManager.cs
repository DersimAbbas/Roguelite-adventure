using System;
using labb1cloud25.GameManager.Story;
using labb1cloud25.Heroes;
using labb1cloud25.Villians;

namespace labb1cloud25.GameManager.Combat;

public static class BattleManager
{
    private static readonly Random _rng = new();

    private enum VorkathPhase
    {
        TeleGraph,
        Dragonfire,
        Recharge,
        Normal,
    }

    private static Dictionary<Enemy, VorkathPhase> _vorkathPhases = new();

    public static bool StartBattle(Hero hero, Enemy enemy, int potions = 2)
    {
        // Defensive clear in case callers forgot to clear before battle
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(
            $"\n>>> BATTLE START: {hero.Name} ({hero.ClassName}) vs {enemy.Name} <<<\n"
        );
        Console.ResetColor();

        bool defending = false;

        if (IsVorkath(enemy) && !_vorkathPhases.ContainsKey(enemy))
        {
            _vorkathPhases[enemy] = VorkathPhase.TeleGraph;
        }
        _vorkathPhases[enemy] = VorkathPhase.TeleGraph;

        while (!hero.IsDead && !enemy.IsDead)
        {
            ShowHud(hero, enemy, potions);

            Console.WriteLine("1) Attack   2) Defend   3) Ability   4) Use Potion   5) Flee");
            Console.Write("Choose action: ");
            var action = Console.ReadKey(intercept: true).KeyChar;
            Console.WriteLine();

            switch (action)
            {
                case '1':
                {
                    var (dmg, log) = hero.BasicAttack(_rng);
                    Console.WriteLine(log);
                    ApplyDamageToEnemy(dmg, enemy);
                    defending = false;
                    EnemyTurn(hero, enemy, defending);
                    break;
                }

                case '2':
                    Console.WriteLine($"{hero.Name} braces for impact. (Incoming damage halved)");
                    defending = true;
                    EnemyTurn(hero, enemy, defending);
                    break;

                case '3':
                {
                    if (!hero.CanUseAbility())
                    {
                        Console.WriteLine("Your ability is recharging!");
                        defending = false;
                        EnemyTurn(hero, enemy, defending);
                        break;
                    }

                    var (cast, dmg, log) = hero.TryUseAbility(_rng);
                    Console.WriteLine(log);
                    if (cast)
                        ApplyDamageToEnemy(dmg, enemy);
                    defending = false;
                    // Optional: let enemy act only if ability failed; keep as-is by design
                    break;
                }

                case '4':
                {
                    if (potions <= 0)
                    {
                        Console.WriteLine("You have no potions left!");
                    }
                    else
                    {
                        potions--;
                        hero.Heal(18);
                        Console.WriteLine($"{hero.Name} drinks a potion. (+18 HP)");
                    }
                    defending = false;
                    EnemyTurn(hero, enemy, defending);
                    break;
                }

                case '5':
                    if (TryFlee(enemy))
                        return false;
                    defending = false;
                    break;

                default:
                    Console.WriteLine("You hesitate...");
                    defending = false;
                    EnemyTurn(hero, enemy, defending);
                    break;
            }

            if (enemy.IsDead)
                break;

            if (IsVorkath(enemy))
                EnemyTurn(hero, enemy, defending);

            hero.TickRound();
        }

        Console.WriteLine(
            enemy.IsDead ? $"\n{enemy.Name} collapses. Victory!" : $"\n{hero.Name} falls..."
        );

        Thread.Sleep(300);

        Console.Clear();
        return enemy.IsDead;
    }

    private static void ShowHud(Hero hero, Enemy enemy, int potions)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(
            $"\n[{hero.ClassName}] {hero.Name} HP: {hero.HP}/{hero.MaxHP}  |  Potions: {potions}  |  {GetResourceHud(hero)}"
        );
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"{enemy.Name} HP: {enemy.HP}/{enemy.MaxHP}\n");
        Console.ResetColor();
    }

    private static string GetResourceHud(Hero hero)
    {
        return hero switch
        {
            Mage m => $"Mana: {m.Mana}/{m.MaxMana}",
            Rogue r => $"Energy: {r.Energy}/{r.MaxEnergy}",
            Warrior w => $"Stamina: {w.Stamina}/{w.MaxStamina}",
            _ => "",
        };
    }

    private static void EnemyTurn(Hero hero, Enemy enemy, bool heroDefending)
    {
        bool useSpecial = _rng.NextDouble() < 0.25;

        int baseRoll = enemy.Attack + _rng.Next(-2, 3);
        int raw = Math.Max(1, baseRoll);
        if (useSpecial)
            raw = (int)Math.Round(raw * 1.35);

        int mitigated = hero.Mitigate(raw, heroDefending);
        int dmg = DamageWithCrit(mitigated, critChance: 0.05);

        Console.WriteLine(
            useSpecial ? $"{enemy.Name} uses {enemy.Special}!" : $"{enemy.Name} attacks!"
        );

        AdventureResources.WriteLineColored($"{enemy.Name} deals {dmg} damage.", ConsoleColor.Red);
        hero.TakeDamage(dmg);
    }

    private static int DamageWithCrit(int baseDamage, double critChance)
    {
        if (_rng.NextDouble() < critChance)
        {
            AdventureResources.WriteLineColored("Critical hit!", ConsoleColor.Yellow);
            return (int)Math.Round(baseDamage * 1.5);
        }
        return baseDamage;
    }

    private static void ApplyDamageToEnemy(int dmg, Enemy enemy)
    {
        AdventureResources.WriteLineColored($"You hit {enemy.Name} for {dmg} damage.", ConsoleColor.Green);
        enemy.TakeDamage(dmg);
    }

    private static bool TryFlee(Enemy enemy)
    {
        double chance =
            enemy.Name.Contains("Goblin", StringComparison.OrdinalIgnoreCase) ? 0.75
            : enemy.Name.Contains("Harpy", StringComparison.OrdinalIgnoreCase) ? 0.35
            : 0.55;

        if (_rng.NextDouble() < chance)
        {
            Console.WriteLine("You slip away into the shadows...");
            return true;
        }
        Console.WriteLine("You fail to escape!");
        return false;
    }

    private static bool IsVorkath(Enemy e) =>
        e.Name.Contains("Vorkath", StringComparison.OrdinalIgnoreCase);
}
