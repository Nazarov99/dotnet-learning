using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace CSharpBasics;

public static class JsonLab
{
    public static void Run()
    {
        // 1. Сериализация кортежа по умолчанию (вернёт "{}")
        (string Title, bool IsDone) t = ("Купить молоко", false);
        string jsonTupleDefault = JsonSerializer.Serialize(t);
        Console.WriteLine($"1. Кортеж без настроек: {jsonTupleDefault}");

        // 2. Сериализация кортежа с IncludeFields = true
        var tupleOptions = new JsonSerializerOptions { IncludeFields = true };
        string jsonTupleWithFields = JsonSerializer.Serialize(t, tupleOptions);
        Console.WriteLine($"2. Кортеж с IncludeFields: {jsonTupleWithFields}");

        // 3. Сериализация record по умолчанию (кириллица экранируется в \u041A...)
        var todo = new TodoItem(1, "Купить молоко", false);
        string jsonRecordDefault = JsonSerializer.Serialize(todo);
        Console.WriteLine($"3. Record без настроек: {jsonRecordDefault}");

        // 4. Сериализация record с читаемой кириллицей и форматированием
        var prettyOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            WriteIndented = true
        };
        string json = JsonSerializer.Serialize(todo, prettyOptions);
        Console.WriteLine($"4. Record красивый:\n{json}");

        // 5. Десериализация обратно в объект TodoItem
        TodoItem? item = JsonSerializer.Deserialize<TodoItem>(json);
        Console.WriteLine($"5. После десериализации: {item}");
        
    }
}

public record TodoItem(int Id, string Title, bool IsDone);