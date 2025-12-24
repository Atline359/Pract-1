using System;
using System.Collections.Generic;
using System.Linq;

public class Wolf
{
    private int _level = 1;
    private double _healthPoints = 100.0;
    private readonly Meat[] _meatStack;
    private static readonly Random _random = new Random();

    public string Name { get; private set; }
    public int Level => _level;
    public double HealthPoints => _healthPoints;

    public Wolf(string name)
    {
        Name = name;
        _meatStack = new Meat[_random.Next(1, 10)];
    }

    public bool LevelIncrease(int byHow)
    {
        if (_level <= 20)
        {
            _level += byHow;
            HealthIncreaseByLevel();
            return true;
        }
        return false;
    }

    private void HealthIncreaseByLevel()
    {
        // log2(x) = ln(x) / ln(2)
        double log2Value = Math.Log(_healthPoints) / Math.Log(2.0);
        _healthPoints = Math.Round(8.0 * (Math.Pow(_healthPoints, Math.E) + log2Value), 2);
    }

    public Wolf MemberwiseCopy()
    {
        return new Wolf(Name)
        {
            _level = this._level,
            _healthPoints = this._healthPoints
        };
    }
    
    public bool TakeDamage(double damage)
    {
        if (_healthPoints - damage <= 0)
        {
            _healthPoints = 0;
            return false; // Волк умер
        }
        _healthPoints -= damage;
        return true; // Волк выжил
    }

    public Meat[] LootIt()
    {
        if (_healthPoints != 0)
            throw new MethodAccessException("Метод может быть вызван только для объекта с нулевым здоровьем!");

        for (var i = 0; i < _meatStack.Length; i++)
        {
            _meatStack[i] = new Meat(
                _random.NextDouble() * _random.Next(0, 50),
                "Сырое волчье мясо"
            );
        }

        return _meatStack;
    }
}
