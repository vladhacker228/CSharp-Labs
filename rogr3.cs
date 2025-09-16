using System;

class ArraysWork
{
    public static void Main()
    {
        // ===== a. Двумерный массив =====
        Console.WriteLine("=== Таблица чисел ===");
        int[,] grid = new int[3, 4]
        {
            { 12, 15, 18, 21 },
            { 5, 10, 20, 25 },
            { 7, 14, 28, 35 }
        };

        for (int row = 0; row < grid.GetLength(0); row++)
        {
            for (int col = 0; col < grid.GetLength(1); col++)
            {
                Console.Write($"{grid[row, col],6}");
            }
            Console.WriteLine();
        }

        // ===== b. Одномерный массив строк =====
        Console.WriteLine("\n=== Список фруктов ===");
        string[] fruits = { "Яблоко", "Банан", "Апельсин", "Груша" };

        Console.WriteLine("Исходный список:");
        foreach (string f in fruits)
        {
            Console.WriteLine(f);
        }

        Console.WriteLine($"Количество фруктов: {fruits.Length}");

        Console.Write("Введите индекс для замены (0-3): ");
        int idx = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите новое название: ");
        string newFruit = Console.ReadLine();

        if (idx >= 0 && idx < fruits.Length)
        {
            fruits[idx] = newFruit;
        }
        else
        {
            Console.WriteLine("Такого индекса нет!");
        }

        Console.WriteLine("Список после изменения:");
        foreach (string f in fruits)
        {
            Console.WriteLine(f);
        }

        // ===== c. Ступенчатый массив =====
        Console.WriteLine("\n=== Ступенчатый массив температур ===");
        double[][] temps = new double[3][];

        temps[0] = new double[2];
        temps[1] = new double[3];
        temps[2] = new double[4];

        for (int i = 0; i < temps.Length; i++)
        {
            for (int j = 0; j < temps[i].Length; j++)
            {
                Console.Write($"Введите температуру [{i},{j}]: ");
                temps[i][j] = Convert.ToDouble(Console.ReadLine());
            }
        }

        Console.WriteLine("Результат ввода:");
        for (int i = 0; i < temps.Length; i++)
        {
            for (int j = 0; j < temps[i].Length; j++)
            {
                Console.Write($"{temps[i][j],8}");
            }
            Console.WriteLine();
        }

        // ===== d. Неявно типизированные переменные =====
        Console.WriteLine("\n=== var-примеры ===");
        var numbers = new[] { 100, 200, 300 };
        var city = "Минск";

        Console.Write("Числа: ");
        foreach (var n in numbers)
        {
            Console.Write($"{n} ");
        }
        Console.WriteLine();

        Console.WriteLine($"Город: {city}");
    }
}
