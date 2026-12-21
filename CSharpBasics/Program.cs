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


//decimal amountInTjs = ReadPositiveDecimal("Введите сумму в сомони (TJS): ");
//decimal usdRate = ReadPositiveDecimal("Введите курс доллара (сколько сомони за 1 USD): ");

//decimal result = amountInTjs / usdRate;

//Console.WriteLine($"\nРезультат: {amountInTjs:F2} TJS = {result:F2} USD");
//
//static decimal ReadPositiveDecimal(string prompt)
//{
//    while (true)
//    {
//        Console.Write(prompt);
//        string? input = Console.ReadLine()?.Trim();
//
//        // 1. Проверка на пустой ввод
//        if (string.IsNullOrEmpty(input))
//        {
//            Console.WriteLine("Ошибка: ввод не может быть пустым. Попробуйте снова.\n");
//            continue;
//        }
//
//        // 2. Унификация разделителя: меняем запятую на точку для InvariantCulture
//        string normalizedInput = input.Replace(',', '.');
//
//        // 3. Безопасный парсинг без привязки к языку ОС
//        if (!decimal.TryParse(normalizedInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
//        {
//            Console.WriteLine("Ошибка: введите корректное число (например, 100 или 10.5). Попробуйте снова.\n");
//            continue;
//        }
//
//        // 4. Проверка, что число строго больше 0
//        if (value <= 0)
//        {
//            Console.WriteLine("Ошибка: значение должно быть больше 0. Попробуйте снова.\n");
//            continue;
//        }
//
//        return value;
//    }
//}

//foreach (var c in new[] { 200, 201, 301, 404, 422, 503, 42 })
//    Console.WriteLine($"{c}: {Classify(c)}");
//
//string Classify(int code) => code switch
//{
//    404 => "Не найдено",
//    >= 200 and <= 299 => "Успех",
//    >= 300 and <= 399 => "Перенаправление",
//    >= 400 and <= 499 => "Ошибка клиента",
//    >= 500 and <= 599 => "Ошибка сервера",
//    _ => "Неизвестный код"   
//};

//for (int i = 1; i <= 30; i++)
//{
//    var text = (i % 3, i % 5) switch
//    {
//        (0, 0) => "FizzBuzz",
//        (0, _)=> "Fizz",
//        (_, 0) => "Buzz",
//        _ => i.ToString()
//    };
//    
//    Console.WriteLine(text);
//}


//Console.WriteLine($"Сумма цифр числа 98765: {SumDigits(98765)}");
//
//int SumDigits(int number)
//{
//    int temp = Math.Abs(number);
//    int sum = 0;
//    
//    while (temp > 0)
//    {
//        sum += temp % 10;
//        temp /= 10;
//    }
//    return sum;
//}   


//int[] temps = [-5, 3, -12, 0, 7, -1, 4];
//
//
//if (temps.Length == 0)
//{
//    Console.WriteLine("Массив температур пуст.");
//    return;
//}
//
//int min = temps[0];
//int max = temps[0];
//int sum = 0;
//int belowZeroCount = 0;
//
//foreach (int temp in temps)
//{
//    if (temp < min)
//    {
//        min = temp;
//    }
//
//    if (temp > max)
//    {
//        max = temp;
//    }
//
//    if (temp < 0)
//    {
//        belowZeroCount++;
//    }
//
//    sum += temp;
//}
//
//
//double average = (double)sum / temps.Length;
//
//Console.WriteLine($"Минимум: {min}°C");
//Console.WriteLine($"Максимум: {max}°C");
//Console.WriteLine($"Средняя температура: {average:F2}°C");
//Console.WriteLine($"Дней ниже нуля: {belowZeroCount}");


//int secretNumber = Random.Shared.Next(1, 101);
//int attempts = 0;
//bool isGuessed = false;
//
//Console.WriteLine("=== Игра «Угадай число» ===");
//Console.WriteLine("Я загадал число от 1 до 100. Попробуй угадать (или введи 'q' для выхода).\n");
//
//do
//{
//    Console.Write("Ваш вариант: ");
//    string? input = Console.ReadLine()?.Trim();
//    
//    if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
//    {
//        Console.WriteLine($"Игра прервана. Было загадано число {secretNumber}.");
//        break;
//    }
//    
//    if (!int.TryParse(input, out int guess) || guess < 1 || guess > 100)
//    {
//        Console.WriteLine("Ошибка: введите целое число от 1 до 100.\n");
//        continue;
//    }
//    
//    attempts++;
//
//    if (guess < secretNumber)
//    {
//        Console.WriteLine("Больше!\n");
//    }
//    else if (guess > secretNumber)
//    {
//        Console.WriteLine("Меньше!\n");
//    }
//    else
//    {
//        isGuessed = true;
//        Console.WriteLine($"\nУгадал за {attempts} попыток!");
//    }
//
//} while (!isGuessed);


