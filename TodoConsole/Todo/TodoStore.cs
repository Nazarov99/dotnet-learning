namespace TodoConsole.Todo;

public static class TodoStore
{
    private static readonly Dictionary<int, (string Title, bool IsDone)> _tasks = new();
    private static int _nextId = 1;
    public const int MaxTitleLength = 100;
    
    public static (int id, string title) Add(string title)
    {
        int id = _nextId++;
        _tasks[id] = (title, false);
        return (id, title);
    }

    public static bool Complete(int id)
    {
        if (!_tasks.TryGetValue(id, out var task))
            return false;

        _tasks[id] = (task.Title, true);
        return true;
    }

    public static bool Undo(int id)
    {
        if (!_tasks.TryGetValue(id, out var task))
            return false;
        
        _tasks[id] = (task.Title, false);
        return true;
    }

    public static bool Edit(int id, string title)
    {
        if (!_tasks.TryGetValue(id, out var task))
            return false;
        
        if (task.Title == title)
            return false;
        
        _tasks[id] = (title, task.IsDone);
        return true;
    }

    public static bool Remove(int id)
    {
        return _tasks.Remove(id);
    }

    public static IReadOnlyDictionary<int, (string Title, bool IsDone)> GetAll()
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