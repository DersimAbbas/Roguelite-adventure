using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb1cloud25.Goodies;

public class Shop
{
    public HealthPotion HealthPotion { get; set; }
    public ManaPotion ManaPotion { get; set; }

    public Shop(HealthPotion healthPotion, ManaPotion manaPotion)
    {
        HealthPotion = healthPotion;
        ManaPotion = manaPotion;
    }
}

public class HealthPotion
{
    public string Name { get; set; } = "Health Potion";
    public int Price { get; set; }
    public int Heal { get; set; }

    public HealthPotion(string name, int price, int heal)
    {
        Name = name;
        Price = price;
        Heal = heal;
    }

    public void Use()
    {
        int[] possibleHeals = { 15, 18, 25, 27, 30 };
        Random random = new();

        Heal = possibleHeals[random.Next(possibleHeals.Length)];

        Console.WriteLine($"You use the {Name}. Effect: {Heal}");
    }
}

public class ManaPotion
{
    public string Name { get; set; } = "Mana Potion";
    public int Price { get; set; }
    public int Restore { get; set; }

    public ManaPotion(string name, int price, int restore)
    {
        Name = name;
        Price = price;
        Restore = restore;
    }

    public void Use()
    {
        int[] possibleRestores = { 15, 18, 25, 27, 30 };
        Random random = new();
        Restore = possibleRestores[random.Next(possibleRestores.Length)];
        Console.WriteLine($"You use the {Name}. Effect: {Restore}");
    }
}
