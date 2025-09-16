using System;
class Program
{

    static void run()
    {
        bool b = true;
        byte by = 200;
        sbyte sb = -100;
        short sh = -30000;
        ushort ush = 60000;
        int i = -123456;
        uint ui = 123456u;
        long l = -9000000000000L;
        ulong ul = 18446744073709551615UL;
        char ch = 'H';
        float f = 3.14f;
        double d = 2.718281828;
        decimal m = 79228162514264337593543950335m;
        string s = "hello word";
        object ob = "Обьект";

        Console.WriteLine("1) Примитивы (инициализация и вывод)");
        Console.WriteLine($"bool: {b}, byte: {by}, sbyte: {sb}, short: {sh}, ushort: {ush}");
        Console.WriteLine($"int: {i}, uint: {ui}, long: {l}, ulong: {ul}");
        Console.WriteLine($"char: {ch}, float: {f}, double: {d}, decimal: {m}");
        Console.WriteLine($"string: {s}");
        Console.WriteLine($"obj: {ob}");

        Console.WriteLine("Ввести символ");
        string imput = Console.ReadLine();
        Console.WriteLine($"Символ: {imput}");

        Console.WriteLine("\n===) Неявные приведения ===");

        int i1 = 42;
        long intlong = i1;
        double longdobl = intlong;
        float intflot = i1;
        decimal intdec = i1;
        uint byun = by;

        Console.WriteLine($"{intlong}, {longdobl}, {intflot}, {intdec}, {byun}");


        Console.WriteLine("\n===) Явные приведения ===");
        double dd = 123.456;
        int et = (int)dd;
        short es = (short)i1;
        char ec = (char)65;
        int eu = (int)ui;

        Console.WriteLine($"{et}, {es}, {ec}, {eu}");

        Console.WriteLine("\n=== Convert ===");
        string numText = "123";
        int conin = Convert.ToInt32(numText);
        string tostrin = Convert.ToString(999);
        bool FromInt = Convert.ToBoolean(1);
        Console.WriteLine($"{conin}, {tostrin}, {FromInt}");


        Console.WriteLine("\n=== Упаковка и распаковка ===");
        int chs = 81;
        object closed = chs;
        int opened = (int)closed;
        Console.WriteLine($"yпаковка: {closed} pаспаковка {opened}");

        Console.WriteLine("\n=== Неявно типизировано ===");
        var tex = "Текст";
        Console.WriteLine($"Вар текст: {tex}");

        Console.WriteLine("\n=== Nullable ===");
        int? nullab = null;
        Console.WriteLine($"Nullable ничего = {nullab}");
        nullab = 123;
        Console.WriteLine($"Теперь значение = {nullab}");


        Console.WriteLine("\n=== Ошибка с var ===");
        var num = 5; // num это int

        Console.WriteLine($"num = {num}, тип = {num.GetType().Name}");
    }
}

