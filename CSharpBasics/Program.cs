using System.Globalization;
using CSharpBasics;
using CSharpBasics.Utils;
using Humanizer;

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

//static decimal ReadPositiveDecimal(string prompt)
//{
    //while (true)
    //{
        //Console.Write(prompt);
        //string? input = Console.ReadLine()?.Trim();

        // 1. Проверка на пустой ввод
        //if (string.IsNullOrEmpty(input))
        //{
            //Console.WriteLine("Ошибка: ввод не может быть пустым. Попробуйте снова.\n");
            //continue;
        //}

        // 2. Унификация разделителя: меняем запятую на точку для InvariantCulture
        //string normalizedInput = input.Replace(',', '.');

        // 3. Безопасный парсинг без привязки к языку ОС
        //if (!decimal.TryParse(normalizedInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
        //{
            //Console.WriteLine("Ошибка: введите корректное число (например, 100 или 10.5). Попробуйте снова.\n");
            //continue;
        //}

        // 4. Проверка, что число строго больше 0
        //if (value <= 0)
        //{
            //Console.WriteLine("Ошибка: значение должно быть больше 0. Попробуйте снова.\n");
            //continue;
        //}

        //return value;
    //}
//}

    //int[] nums = new int[3];        // [0, 0, 0] — значения по умолчанию
    //int[] primes = [2, 3, 5, 10, 11];    // сразу со значениями (C# 12)
    //nums[0] = 10;
    //Console.WriteLine(primes.Length);   // 4
// nums.Add(1);  — у массива нет Add: размер фиксирован



    //var prices = new Dictionary<string, decimal>
    //{
        //["apple"] = 12.5m,
        //["milk"] = 9m
    //};

    //prices.Add("apple", 1m);
    //prices["apple"] = 1m;
    //var x = prices["cheese"];      
    
    
    // --- Список ---
    //var list = new List<int> { 1, 2, 3 };
    //AddToList(list);
    //Console.WriteLine($"Список после функции: {list.Count} элементов");

// --- Число ---
    //int number = 5;
    //Increment(number);
    //Console.WriteLine($"Число после функции: {number}");

    //void AddToList(List<int> items)
    //{
        //items.Add(99);
        //Console.WriteLine($"  внутри AddToList: {items.Count} элементов");
    //}

    //void Increment(int x)
    //{
        //x++;
        //Console.WriteLine($"  внутри Increment: {x}");
    //}
    
    
    //var cart = new List<(string Name, decimal Price, int Qty)>
    //{
    //    ("Плов", 45m, 2),
    //    ("Самса", 12m, 5),
    //    ("Чай", 8m, 3),
    //    ("Торт", 250m, 1)
    //};
//
    //cart.Add(("Торт",250m, 1));
    //
    //Console.WriteLine(CalculateTotal(cart));
//
    //decimal CalculateTotal(List<(string Name, decimal Price, int Qty)> items)
    //{
    //    decimal total = 0;
    //    
    //    foreach (var item in items)
    //    {
    //        total += item.Price * item.Qty;
    //    }
//
    //    decimal finalTotal = total > 500m ? total * 0.9m : total;
    //    
    //    return finalTotal;
    //}
    
    
    //var result = CountWords("мама мыла раму мама");
    //
    //foreach (var (word, count) in result)
    //    Console.WriteLine($"{word}: {count}");
//
    //Dictionary<string, int> CountWords(string text)
    //{
    //    var counts = new Dictionary<string, int>();
    //    string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//
    //    foreach (var word in words)
    //    {
    //        counts.TryGetValue(word, out int current);   
    //        counts[word] = current + 1;
    //    }
//
    //    return counts;
    //}
    
    //var input = new List<int> { 3, 1, 3, 2, 1 };
    //var result = Unique(input);
//
    //Console.WriteLine(string.Join(", ", result));   // 3, 1, 2
    //Console.WriteLine(string.Join(", ", input));    // 3, 1, 3, 2, 1 — оригинал не изменился
//
    //List<int> Unique(List<int> numbers)
    //{
    //    var result = new List<int>();     // ответ в нужном порядке
//
    //    foreach (var n in numbers)
    //    {
    //        if (!result.Contains(n))
    //        {
    //            result.Add(n);
    //        }
    //    }
//
    //    return result;
    //}
    
    //var phoneBook = new Dictionary<string, string>();
//
    //while (true)
    //{
    //    Console.Write("> ");
    //    string? input = Console.ReadLine();
    //    if (string.IsNullOrWhiteSpace(input)) continue;
//
    //    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    //    string command = parts[0];
//
    //    switch (command)
    //    {
    //        case "add":
    //            if (parts.Length != 3)
    //            {
    //                Console.WriteLine("Формат: add Имя Телефон");
    //                break;
    //            }
    //            if (!phoneBook.ContainsKey(parts[1]))
    //            {
    //                phoneBook.Add(parts[1], parts[2]);
    //                Console.WriteLine("Добавлен: " + parts[1]);
    //            }
    //            else
    //            {
    //                Console.WriteLine("Контакт уже существует");
    //            }
    //            break;
    //        case "get":
    //            if (parts.Length != 2)
    //            {
    //                Console.WriteLine("Формат: get Имя");
    //                break;
    //            }
    //            if (phoneBook.TryGetValue(parts[1], out string? phone))
    //            {
    //                Console.WriteLine($"{parts[1]}: {phone}");
    //            }
    //            else
    //            {
    //                Console.WriteLine("Не найдено");
    //            }
    //            break;
    //        case "list":
    //            if (phoneBook.Count == 0)
    //            {
    //                Console.WriteLine("Книга пуста");
    //                break;
    //            }
    //            
    //            foreach (var entry in phoneBook)
    //            {
    //                Console.WriteLine($"{entry.Key}: {entry.Value}");
    //            }
    //            break;
    //        case "remove":
    //            if (parts.Length != 2)
    //            {
    //                Console.WriteLine("Формат: remove Имя");
    //                break;
    //            }
    //            if (phoneBook.ContainsKey(parts[1]))
    //            {
    //                phoneBook.Remove(parts[1]);
    //                Console.WriteLine($"Удалён: {parts[1]}");
    //            }
    //            else
    //            {
    //                Console.WriteLine("Не найдено");
    //            }
    //            break;
    //        case "exit":
    //            Console.WriteLine("До свидания!");
    //            return;
    //        default:
    //            Console.WriteLine("Неизвестная команда");
    //            break;
    //    }
    //}


    //Console.WriteLine(StringTools.Truncate("Очень длинный текст", suffix: ">"));

    //Console.WriteLine(StringTools.TryParseAge("25", out _));
    
    //Console.WriteLine(StringTools.Sum(1, 2, 3));
    
    //Console.WriteLine(StringTools.Format(1234.5m)); 
    
    
    //int n = 1;  
    //
    //ParamLab.A(n); 
    //
    //Console.WriteLine(n);
    //
    //int m = 1; 
    //
    //ParamLab.B(ref m); 
    //
    //Console.WriteLine(m);
    //
    //var l = new List<int> { 1 }; 
    //
    //ParamLab.C(l); 
    //
    //Console.WriteLine(string.Join(",", l));
    
    
    
    //var ru = new CultureInfo("ru-RU");
    //Console.WriteLine("user_first_name".Humanize());
    //Console.WriteLine(DateTime.UtcNow.AddHours(-3).Humanize(culture: ru));
    //Console.WriteLine(TimeSpan.FromMinutes(90).Humanize(2, culture: ru));
    //Console.WriteLine(1234.ToWords(ru));
    //Console.WriteLine("файл".ToQuantity(5));
    
    
    JsonLab.Run();
    
    
    
    
    
    
    
    
    