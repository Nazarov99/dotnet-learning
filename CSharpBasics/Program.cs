using System.Globalization;

// 1. Типы и GetType
//var a = 42;
//var b = 42L;
//var c = 4.2;
//var d = 4.2m;
//Console.WriteLine($"{a.GetType()} {b.GetType()} {c.GetType()} {d.GetType()}");

// 2. Переполнение
//int max = int.MaxValue;
//Console.WriteLine(max + 1);
// потом оберни в checked { Console.WriteLine(max + 1); } — что будет?

// 3. double и decimal
//Console.WriteLine(0.1 + 0.2);
//Console.WriteLine(0.1m + 0.2m);
//Console.WriteLine(0.1 + 0.2 == 0.3);

// 4. Округление
//Console.WriteLine(Math.Round(2.5));
//Console.WriteLine(Math.Round(3.5));
//Console.WriteLine(Math.Round(2.5, MidpointRounding.AwayFromZero));
//Console.WriteLine((int)2.99);

// 5. Truthy — раскомментируй и прочитай ошибку компилятора
// int count = 5;
// if (count) Console.WriteLine("есть");

//string? input = Console.ReadLine();     // почему ReadLine возвращает string?, а не string?
//Console.WriteLine(input?.Length ?? 0);         // какое предупреждение покажет Rider?


decimal amountInTjs = ReadPositiveDecimal("Введите сумму в сомони (TJS): ");
decimal usdRate = ReadPositiveDecimal("Введите курс доллара (сколько сомони за 1 USD): ");

decimal result = amountInTjs / usdRate;

Console.WriteLine($"\nРезультат: {amountInTjs:F2} TJS = {result:F2} USD");

static decimal ReadPositiveDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();

        // 1. Проверка на пустой ввод
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Ошибка: ввод не может быть пустым. Попробуйте снова.\n");
            continue;
        }

        // 2. Унификация разделителя: меняем запятую на точку для InvariantCulture
        string normalizedInput = input.Replace(',', '.');

        // 3. Безопасный парсинг без привязки к языку ОС
        if (!decimal.TryParse(normalizedInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
        {
            Console.WriteLine("Ошибка: введите корректное число (например, 100 или 10.5). Попробуйте снова.\n");
            continue;
        }

        // 4. Проверка, что число строго больше 0
        if (value <= 0)
        {
            Console.WriteLine("Ошибка: значение должно быть больше 0. Попробуйте снова.\n");
            continue;
        }

        return value;
    }
}