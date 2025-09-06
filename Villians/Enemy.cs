using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.Villians;

public class Enemy
{
    public string Name { get; }
    public int MaxHP { get; }
    public int HP { get; private set; }
    public int Attack { get; }
    public int Defense { get; }
    public string Special { get; }

    public Enemy(string name, int hp, int attack, int defense, string special)
    {
        Name = name;
        MaxHP = hp;
        HP = hp;
        Attack = attack;
        Defense = defense;
        Special = special;
    }

    public void TakeDamage(int amount) => HP = Math.Max(0, HP - amount);

    public bool IsDead => HP <= 0;
}
