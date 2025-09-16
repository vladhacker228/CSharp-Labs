using System;

class TuplesDemo
{
    public static void Run()
    {
        // ===== a. Кортеж из 5 элементов =====
        (int, string, char, string, ulong) info = (42, "Tree", 'X', "River", 9876543210UL);

        // ===== b. Вывод кортежа =====
        Console.WriteLine("=== Работа с кортежами ===");
        Console.WriteLine($"Полностью: {info}");
        Console.WriteLine($"Выборочно: первый = {info.Item1}, третий = {info.Item3}, четвёртый = {info.Item4}");

        // ===== c. Распаковка кортежа =====
        Console.WriteLine("\n=== Распаковка ===");

        // Способ 1: именованные переменные
        (int num, string obj, char mark, string place, ulong bigVal) = info;
        Console.WriteLine($"num = {num}, obj = {obj}, mark = {mark}, place = {place}, bigVal = {bigVal}");

        // Способ 2: с использованием _
        (int onlyNum, _, _, string onlyPlace, _) = info;
        Console.WriteLine($"Частично: onlyNum = {onlyNum}, onlyPlace = {onlyPlace}");

        // Способ 3: var
        var (x, y, z, w, q) = info;
        Console.WriteLine($"Через var: {x}, {y}, {z}, {w}, {q}");

        // ===== d. Сравнение кортежей =====
        Console.WriteLine("\n=== Сравнение ===");
        var t1 = (5, "cat");
        var t2 = (5, "cat");
        var t3 = (8, "dog");

        Console.WriteLine($"t1 == t2: {t1 == t2}");
        Console.WriteLine($"t1 == t3: {t1 == t3}");
    }
}
