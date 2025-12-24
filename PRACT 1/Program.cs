using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Практическая работа №1: Ссылочные и значимые типы ===");
        
        // 1. Демонстрация ссылочного типа
        Console.WriteLine("\n1. Демонстрация ссылочного типа:");
        var wolf1 = new Wolf("Степной Волк");
        var wolfRef = wolf1;
        wolf1.LevelIncrease(1);
        Console.WriteLine($"Уровень волка (ссылка): {wolfRef.Level}");

        // 2. Демонстрация копирования
        Console.WriteLine("\n2. Демонстрация копирования:");
        var wolf2 = wolf1.MemberwiseCopy();
        wolf1.LevelIncrease(1);
        Console.WriteLine($"Уровень волка (копия): {wolf2.Level}");

        // 3. Работа с перечислениями
        Console.WriteLine("\n3. Работа с перечислениями:");
        var aggression1 = AggressionType.Calm;
        var aggression2 = aggression1;
        aggression1 = AggressionType.Peaceful;
        Console.WriteLine($"Агрессия 2: {aggression2}");

        // 4. Демонстрация боксинга
        Console.WriteLine("\n4. Демонстрация боксинга:");
        var id = Guid.NewGuid();
        var boxedString = $"Id {id}";
        var unboxedString = $"ID: {id.ToString()}";
        Console.WriteLine(boxedString);
        Console.WriteLine(unboxedString);

        // 5. Метод без боксинга
        Console.WriteLine("\n5. Generic-метод для избежания боксинга:");
        ProcessValue(42);
        ProcessValue(3.14);

        // 6. Демонстрация структуры
        Console.WriteLine("\n6. Демонстрация структуры Meat:");
        var meat = new Meat(15.5, "Стейк");
        Console.WriteLine($"Мясо: {meat.Name}, Пищевая ценность: {meat.FoodValue:F1}");

        // 7. Демонстрация LootIt
        Console.WriteLine("\n7. Демонстрация метода LootIt:");
        var wolf3 = new Wolf("Тестовый волк");
        try
        {
            wolf3.LootIt();
        }
        catch (MethodAccessException ex)
        {
            Console.WriteLine($"Ожидаемое исключение: {ex.Message}");
        }

        Console.WriteLine("\n=== Демонстрация завершена ===");
        
        // ЗАДАНИЕ 3: Бесконечный бой
        Console.WriteLine("\n=== Задание 3: Бесконечный бой ===");
        
        // Создаем воина и волков
        var warrior = new Warrior("Арагорн");
        var wolves = new List<Wolf>
        {
            new Wolf("Серый"),
            new Wolf("Белый"),
            new Wolf("Черный")
        };

        Console.WriteLine($"Воин {warrior.Name} начинает битву с {wolves.Count} волками!");
        Console.WriteLine($"Начальное здоровье воина: {warrior.Health}");

        Random rand = new Random();
        int round = 1;
        int wolvesKilled = 0;
        bool warriorAlive = true;
        int healthTreatment = 3;

        // Основной цикл боя
        while (warriorAlive)
        {
            while (warriorAlive && wolves.Count > 0)
            {
                Console.WriteLine($"\n--- Раунд {round} ---");

                // Выбираем волка для атаки
                int wolfIndex = rand.Next(0, wolves.Count);
                var currentWolf = wolves[wolfIndex];

                Console.WriteLine($"Текущий противник: {currentWolf.Name}");
                Console.WriteLine($"Уровень волка: {currentWolf.Level}, Здоровье: {currentWolf.HealthPoints:F1}");

                // Воин атакует волка
                double warriorDamage = rand.Next(10, 30);
                Console.WriteLine($"{warrior.Name} атакует с уроном {warriorDamage}");

                bool wolfKilled = warrior.Fight(currentWolf, warriorDamage);

                if (wolfKilled)
                {
                    wolvesKilled++;
                    wolves.RemoveAt(wolfIndex);
                    Console.WriteLine($"Волк {currentWolf.Name} убит!");
                    Console.WriteLine($"Здоровье {warrior.Name}: {warrior.Health:F}");
                }
                else
                {
                    Console.WriteLine(
                        $"Волк {currentWolf.Name} выжил! Осталось здоровья: {currentWolf.HealthPoints:F1}");

                    // Волк контратакует
                    double wolfDamage = rand.Next(5, 20);
                    Console.WriteLine($"{currentWolf.Name} контратакует с уроном {wolfDamage}");

                    // Используем новый метод для получения урона
                    warrior.ReceiveDamage(wolfDamage);

                    Console.WriteLine($"Здоровье {warrior.Name}: {warrior.Health:F1}");
                }



                // Проверяем, жив ли воин
                if (warrior.Health <= 0)
                {
                    warriorAlive = false;
                    Console.WriteLine($"\n{warrior.Name} погиб в бою!");
                }

                // Лечение
                if (warrior.Health <= 15 && warrior.Health != 0 && healthTreatment > 0)
                {
                    healthTreatment -= 1;
                    Console.WriteLine($"{warrior.Name} выпил зелье лечения! осталось зелей {healthTreatment}.");
                    warrior.HealthHill(50);
                    Console.WriteLine($"Здоровье {warrior.Name}: {warrior.Health:F1}");
                }

                round++;

                // Небольшая пауза для читаемости
                Console.WriteLine("\nПауза... (нажмите любую клавишу для продолжения)");
                Console.ReadKey();
            }

            // Итоги боя
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("ИТОГИ БОЯ:");
            Console.WriteLine(new string('=', 40));

            if (warriorAlive)
            {
                Console.WriteLine($"ПОБЕДА! {warrior.Name} выжил!");
            }
            else
            {
                Console.WriteLine($"ПОРАЖЕНИЕ! {warrior.Name} пал в бою.");
            }

            Console.WriteLine($"Убито волков: {wolvesKilled}");
            Console.WriteLine($"Осталось волков: {wolves.Count}");
            Console.WriteLine($"Финальное здоровье воина: {warrior.Health:F1}");

            if (warriorAlive)
            {
                Console.WriteLine($"Нажми на Enter, чтобы продолжить, или на любую другую кнопку, чтобы закончить");
                if (Console.ReadKey().Key != ConsoleKey.Enter)
                {
                    warriorAlive = false;
                }
                else
                {
                    wolves = new List<Wolf>
                    {
                        new Wolf("Серый"),
                        new Wolf("Белый"),
                        new Wolf("Черный")
                    };
                }
            }
        }

        if (wolves.Count > 0)
        {
            Console.WriteLine("\nВыжившие волки:");
            foreach (var wolf in wolves)
            {
                Console.WriteLine($"- {wolf.Name} (Уровень: {wolf.Level}, Здоровье: {wolf.HealthPoints:F1})");
            }
        }
        
    }

    static void ProcessValue<T>(T value) where T : struct
    {
        Console.WriteLine($"Обработано значение: {value}");
    }
    
    
}

public enum AggressionType
    {
        Peaceful,
        Calm,
        Aggressive
    }
