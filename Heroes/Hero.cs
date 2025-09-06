using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.Heroes;

public abstract class Hero
{
    public string Name { get; }
    public int MaxHP { get; }
    public int HP { get; private set; }
    public int Attack { get; protected set; }
    public int Defense { get; protected set; }

    private int _abilityCooldown = 0;

    protected Hero(string name, int maxHp, int attack, int defense)
    {
        Name = name;
        MaxHP = maxHp;
        HP = maxHp;
        Attack = attack;
        Defense = defense;
    }

    public virtual (int damage, string log) BasicAttack(Random rng)
    {
        int roll = Attack + rng.Next(-2, 3);
        return (Math.Max(1, roll), $"{Name} strikes with a basic attack!");
    }

    public abstract string ClassName { get; }
    public abstract string AbilityName { get; }

    public abstract (bool cast, int damage, string log) TryUseAbility(Random rng);

    public bool CanUseAbility() => _abilityCooldown == 0;

    protected void SetAbilityCooldown(int turns) =>
        _abilityCooldown = Math.Max(_abilityCooldown, turns);

    public void TickRound()
    {
        if (_abilityCooldown > 0)
            _abilityCooldown--;
        OnTickRound();
    }

    protected virtual void OnTickRound() { }

    public void TakeDamage(int dmg) => HP = Math.Max(0, HP - dmg);

    public bool IsDead => HP <= 0;

    public void Heal(int amount)
    {
        HP = Math.Min(MaxHP, HP + amount);
    }

    public int Mitigate(int incoming, bool defending)
    {
        int mitigated = Math.Max(1, incoming - Defense);
        if (defending)
            mitigated = (int)Math.Ceiling(mitigated / 2.0);
        return mitigated;
    }
}

public enum HeroClass
{
    Mage = 1,
    Rogue = 2,
    Warrior = 3,
}

public static class HeroFactory
{
    public static Hero Create(HeroClass cls, string name) =>
        cls switch
        {
            HeroClass.Mage => new Mage(name),
            HeroClass.Rogue => new Rogue(name),
            HeroClass.Warrior => new Warrior(name),
            _ => new Warrior(name),
        };
}
