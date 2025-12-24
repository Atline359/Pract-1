using System;
using System.Collections.Generic;
using System.Linq;

public class Warrior
{
    public string Name { get; set; }
    public double Health { get; private set; } = 100.0;
    private static readonly Random _random = new Random();

    public Warrior(string name)
    {
        Name = name;
    }

    public bool Fight(Wolf wolf, double damage)
    {
        if (!wolf.TakeDamage(damage))
        {
            var meat = wolf.LootIt();
            Health += 50;
            return true; // Волк убит
        }
        return false; // Волк выжил
    }
    
    // Добавляем метод для получения урона
    public void ReceiveDamage(double damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;
    }

    public void HealthHill(int hill)
    {
        Health += hill;
    }
}