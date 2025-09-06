using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.Heroes;

public class Warrior : Hero
{
    public int Stamina { get; private set; }
    public int MaxStamina { get; } = 100;
    public int Strength { get; private set; }

    public Warrior(string name, int hp = 100, int strength = 63, int stamina = 100)
        : base(name, maxHp: hp, attack: 14, defense: 5)
    {
        Strength = strength;
        Stamina = stamina;
    }

    public override string ClassName => "Warrior";
    public override string AbilityName => "Power Strike";

    public override (bool cast, int damage, string log) TryUseAbility(Random rng)
    {
        const int cost = 30;
        if (Stamina < cost)
            return (false, 0, $"{Name} tries to use {AbilityName}, but is winded!");
        Stamina -= cost;

        int dmg = (int)Math.Round(Strength * 1.6) + rng.Next(-4, 5);
        SetAbilityCooldown(1);
        return (true, Math.Max(1, dmg), $"{Name} performs a thunderous {AbilityName}!");
    }

    protected override void OnTickRound()
    {
        Stamina = Math.Min(MaxStamina, Stamina + 12);
    }

    public override (int damage, string log) BasicAttack(Random rng)
    {
        int roll = Attack + rng.Next(-1, 3);
        return (Math.Max(1, roll + 2), $"{Name} swings a heavy strike!");
    }
}
