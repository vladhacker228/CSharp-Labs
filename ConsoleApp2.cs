using System;
using System.Text;

class Task2
{
    public static void run()
    {
        // ===== a. Строковые литералы и сравнение =====
        string lit1 = "Apple";
        string lit2 = "Orange";
        string lit3 = "Apple";

        Console.WriteLine("=== Сравнение строк ===");
        Console.WriteLine($"lit1 = {lit1}, lit2 = {lit2}, lit3 = {lit3}");
        Console.WriteLine($"lit1 == lit2: {lit1 == lit2}");
        Console.WriteLine($"lit1 == lit3: {lit1 == lit3}");
        Console.WriteLine($"lit1.Equals(lit2): {lit1.Equals(lit2)}");
        Console.WriteLine($"String.Compare(lit1, lit2): {String.Compare(lit1, lit2)}");

        // ===== b. Операции со строками =====
        string st1 = "Learning";
        string st2 = "C#";
        string st3 = "strings";

        Console.WriteLine("\n=== Операции со строками ===");
        // Сцепление
        string joined = string.Join(" ", st1, st2, st3);
        Console.WriteLine("Сцепление: " + joined);

        // Копирование
        string copied = string.Copy(st2);
        Console.WriteLine("Копирование: " + copied);

        // Подстрока
        string fragment = joined.Substring(9, 2); // "C#"
        Console.WriteLine("Подстрока: " + fragment);

        // Разделение на слова
        string[] parts = joined.Split(' ');
        Console.WriteLine("Разделение на слова:");
        foreach (var p in parts)
        {
            Console.WriteLine($"- {p}");
        }

        // Вставка подстроки
        string withInsert = joined.Insert(8, " language");
        Console.WriteLine("Вставка: " + withInsert);

        // Удаление подстроки
        string withRemove = joined.Remove(0, 5); // удалим "Learn"
        Console.WriteLine("Удаление: " + withRemove);

        // Интерполяция строк
        Console.WriteLine($"Интерполяция: {st1} {st2} — это {st3}!");

        // ===== c. Пустая и null строки =====
        Console.WriteLine("\n=== Null и Empty строки ===");
        string emptyStr = "";
        string nullStr = null;

        Console.WriteLine($"string.IsNullOrEmpty(emptyStr): {string.IsNullOrEmpty(emptyStr)}");
        Console.WriteLine($"string.IsNullOrEmpty(nullStr): {string.IsNullOrEmpty(nullStr)}");
        Console.WriteLine("Длина пустой строки: " + emptyStr.Length);
        Console.WriteLine("Склеивание текста и null: " + ("Text " + nullStr));

        // ===== d. StringBuilder =====
        Console.WriteLine("\n=== StringBuilder ===");
        StringBuilder strb = new StringBuilder("Example string");

        Console.WriteLine("Исходная строка: " + strb);
        // Удаление символов
        strb.Remove(0, 7); // уберём "Example"
        Console.WriteLine("После удаления: " + strb);

        // Добавление в начало
        strb.Insert(0, "New ");
        Console.WriteLine("После вставки в начало: " + strb);

        // Добавление в конец
        strb.Append(")))");
        Console.WriteLine("После добавления в конец: " + strb);
    }
}
