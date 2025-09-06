using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.Heroes;

public class Mage : Hero
{
    public int Mana { get; private set; }
    public int MaxMana { get; } = 100;
    public int AbilityPower { get; private set; }

    public Mage(string name, int hp = 50, int mana = 100, int ap = 75)
        : base(name, maxHp: hp, attack: 10, defense: 2)
    {
        Mana = mana;
        AbilityPower = ap;
    }

    public override string ClassName => "Mage";
    public override string AbilityName => "Arcane Burst";

    public override (bool cast, int damage, string log) TryUseAbility(Random rng)
    {
        const int cost = 20;
        if (Mana < cost)
            return (false, 0, $"{Name} tries to cast {AbilityName}, but lacks mana!");
        Mana -= cost;

        int dmg = (int)Math.Round(AbilityPower * 1.75) + rng.Next(-5, 6);
        SetAbilityCooldown(2);
        return (true, Math.Max(1, dmg), $"{Name} unleashes {AbilityName}!");
    }

    protected override void OnTickRound()
    {
        Mana = Math.Min(MaxMana, Mana + 8);
    }
}
