using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace TodoConsole.Todo;

public static class TodoStore
{
    private static readonly Dictionary<int, TodoItem> _tasks = new();
    private static int _nextId = 1;
    public const int MaxTitleLength = 100;
    
    private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true, Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };
    public static string FilePath { get; } = Path.Combine(AppContext.BaseDirectory, "tasks.json");
    
    public static TodoItem Add(string title)
    {
        int id = _nextId++;
        var item = new TodoItem(id, title, false);
        _tasks[id] = item;
        return item;
    }

    public static bool Complete(int id)
    {
        if (!_tasks.TryGetValue(id, out TodoItem? item))
            return false;
        
        _tasks[id] = item with { IsDone = true };
        return true;
    }

    public static bool Undo(int id)
    {
        if (!_tasks.TryGetValue(id, out TodoItem? item))
            return false;
        
        _tasks[id] = item with { IsDone = false };
        return true;
    }

    public static bool Edit(int id, string title)
    {
        if (!_tasks.TryGetValue(id, out TodoItem? item))
            return false;
        
        if (item.Title == title)
            return false;
        
        _tasks[id] = item with { Title = title };
        
        return true;
    }

    public static bool Remove(int id)
    {
        return _tasks.Remove(id);
    }

    public static IReadOnlyDictionary<int, TodoItem> GetAll()
    {
        return _tasks;
    }

    public static bool IsDone(int id)
    {
        if (!_tasks.TryGetValue(id, out var task))
            return false;
        
        return task.IsDone;
    }

    public static bool Exists(int id)
    {
        return _tasks.ContainsKey(id);
    }
    
    public static void Save()
    {
        List<TodoItem> items = new List<TodoItem>(_tasks.Values);
        items.Sort((a, b) => a.Id.CompareTo(b.Id));
        
        var data = new TodoFile(_nextId, items);
        
        string json = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(FilePath, json);
    }

    public static void Load()
    {
        if (!File.Exists(FilePath))
        {
            return;
        }
        
        string json = File.ReadAllText(FilePath);
        
        TodoFile? data;
        try
        {
            data = JsonSerializer.Deserialize<TodoFile>(json, _jsonOptions);
        }
        catch (JsonException)
        {
            Console.WriteLine("Предупреждение: файл задач повреждён. Начинаем с пустого списка.");
            return;
        }
        
        if (data is null)
        {
            return;
        }
        
        _tasks.Clear();

        if (data.Items is not null)
        {
            foreach (TodoItem item in data.Items)
            {
                _tasks[item.Id] = item;
            }
        }

        _nextId = data.NextId;
    }
}