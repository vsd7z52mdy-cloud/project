using System;

namespace DungeonGameSimple
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Начальные параметры ---
            int heroHp = 100;
            int heroDamage = 20;
            int gold = 0;

            Random rnd = new Random();

            Console.WriteLine("Герой спускается в подземелье...");

            // Этап 1. Вместо for используем while (счетчик комнат)
            int room = 1;
            while (room <= 5 && heroHp > 0)
            {
                Console.WriteLine($"\n=== Вы вошли в комнату №{room} ===");

                int monsterHp = 40 + (room * 10);
                int monsterDamage = 10 + (room * 2);

                Console.WriteLine($"Появился монстр! HP: {monsterHp}, Урон: {monsterDamage}");

                // Этап 2. Боевая система через do while
                // do while сначала делает ход, а потом проверяет условие
                do
                {
                    // 1. Ход героя
                    monsterHp = monsterHp - heroDamage;
                    Console.WriteLine($"Герой бьет монстра на {heroDamage}. У монстра осталось {monsterHp} HP.");

                    // Проверяем, жив ли монстр, прежде чем он ударит
                    if (monsterHp > 0)
                    {
                        // 3. Ход монстра (только если он жив)
                        heroHp = heroHp - monsterDamage;
                        Console.WriteLine($"Монстр бьет героя на {monsterDamage}. У героя осталось {heroHp} HP.");
                    }
                    else
                    {
                        Console.WriteLine("Монстр повержен!");
                    }

                    // 4. Вывод текущего здоровья (если монстр мертв, его HP будет <= 0, это нормально)
                    Console.WriteLine($"--- Состояние: Герой {heroHp} HP, Монстр {monsterHp} HP ---");

                } while (heroHp > 0 && monsterHp > 0); // Крутимся, пока оба живы

                // Завершение комнаты
                if (heroHp > 0)
                {
                    // Герой жив, значит победил в этой комнате
                    int reward = rnd.Next(10, 51);
                    gold = gold + reward;
                    Console.WriteLine($"Комната зачищена! Награда: {reward} золота. Всего золота: {gold}");
                }
                else
                {
                    Console.WriteLine("Герой погиб... Игра окончена.");
                }

                room = room + 1; // Переходим к следующей комнате
            }

            // Финал игры
            if (heroHp > 0 && room > 5)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("ПОЗДРАВЛЯЕМ! Вы прошли все 5 комнат!");
                Console.WriteLine($"Итоговый счет золота: {gold}");
                Console.WriteLine("==================================");
            }
        }
    }
}using System;

namespace DungeonGameSimple
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Начальные параметры ---
            int heroHp = 100;
            int heroDamage = 20;
            int gold = 0;

            Random rnd = new Random();

            Console.WriteLine("Герой спускается в подземелье...");

            // Этап 1. Вместо for используем while (счетчик комнат)
            int room = 1;
            while (room <= 5 && heroHp > 0)
            {
                Console.WriteLine($"\n=== Вы вошли в комнату №{room} ===");

                int monsterHp = 40 + (room * 10);
                int monsterDamage = 10 + (room * 2);

                Console.WriteLine($"Появился монстр! HP: {monsterHp}, Урон: {monsterDamage}");

                // Этап 2. Боевая система через do while
                // do while сначала делает ход, а потом проверяет условие
                do
                {
                    // 1. Ход героя
                    monsterHp = monsterHp - heroDamage;
                    Console.WriteLine($"Герой бьет монстра на {heroDamage}. У монстра осталось {monsterHp} HP.");

                    // Проверяем, жив ли монстр, прежде чем он ударит
                    if (monsterHp > 0)
                    {
                        // 3. Ход монстра (только если он жив)
                        heroHp = heroHp - monsterDamage;
                        Console.WriteLine($"Монстр бьет героя на {monsterDamage}. У героя осталось {heroHp} HP.");
                    }
                    else
                    {
                        Console.WriteLine("Монстр повержен!");
                    }

                    // 4. Вывод текущего здоровья (если монстр мертв, его HP будет <= 0, это нормально)
                    Console.WriteLine($"--- Состояние: Герой {heroHp} HP, Монстр {monsterHp} HP ---");

                } while (heroHp > 0 && monsterHp > 0); // Крутимся, пока оба живы

                // Завершение комнаты
                if (heroHp > 0)
                {
                    // Герой жив, значит победил в этой комнате
                    int reward = rnd.Next(10, 51);
                    gold = gold + reward;
                    Console.WriteLine($"Комната зачищена! Награда: {reward} золота. Всего золота: {gold}");
                }
                else
                {
                    Console.WriteLine("Герой погиб... Игра окончена.");
                }

                room = room + 1; // Переходим к следующей комнате
            }

            // Финал игры
            if (heroHp > 0 && room > 5)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("ПОЗДРАВЛЯЕМ! Вы прошли все 5 комнат!");
                Console.WriteLine($"Итоговый счет золота: {gold}");
                Console.WriteLine("==================================");
            }
        }
    }
}
