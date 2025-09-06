using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.Heroes;

public class Rogue : Hero
{
    public int Energy { get; private set; }
    public int MaxEnergy { get; } = 100;
    public int SpecialAttack { get; private set; }

    public Rogue(string name, int hp = 65, int specialAttack = 100, int energy = 100)
        : base(name, maxHp: hp, attack: 12, defense: 3)
    {
        Energy = energy;
        SpecialAttack = specialAttack;
    }

    public override string ClassName => "Rogue";
    public override string AbilityName => "Stealth Attack";

    public override (bool cast, int damage, string log) TryUseAbility(Random rng)
    {
        const int cost = 35;
        if (Energy < cost)
            return (false, 0, $"{Name} tries to {AbilityName}, but is exhausted!");
        Energy -= cost;

        // High spike with crit bias
        int baseDmg = SpecialAttack + rng.Next(-8, 9);
        bool crit = rng.NextDouble() < 0.25;
        int dmg = crit ? (int)(baseDmg * 1.5) : baseDmg;
        SetAbilityCooldown(1);
        return (
            true,
            Math.Max(1, dmg),
            crit
                ? $"{Name} lands a CRITICAL {AbilityName} from the shadows!"
                : $"{Name} performs a {AbilityName}!"
        );
    }
}
