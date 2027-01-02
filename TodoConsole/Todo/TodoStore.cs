namespace TodoConsole.Todo;

public static class TodoStore
{
    private static readonly Dictionary<int, TodoItem> _tasks = new();
    private static int _nextId = 1;
    public const int MaxTitleLength = 100;
    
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
        
        _tasks[id] = item with { Title = title, IsDone = item.IsDone };
        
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
        if (!_tasks.TryGetValue(id, out var task))
            return false;
        
        return true;
    }
}