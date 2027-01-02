using TodoConsole.Todo;
Console.WriteLine($"Файл: {TodoStore.FilePath}");

TodoStore.Load();

while (true)
{
    Console.Write("> ");
    var (command, argument) = InputParser.ParseCommand(Console.ReadLine());
    var tasks = TodoStore.GetAll();
    
    switch (command)
        {
            case "add":
                if (string.IsNullOrWhiteSpace(argument))
                {
                    Console.WriteLine("Ошибка: укажите текст задачи");
                    break;
                }

                string cleanTitle = argument.Trim();
                if (cleanTitle.Length > TodoStore.MaxTitleLength)
                {
                    Console.WriteLine($"Ошибка: текст длиннее {TodoStore.MaxTitleLength} символов");
                    break;
                }

                var item = TodoStore.Add(cleanTitle);
                TodoStore.Save();
                Console.WriteLine($"Добавлено: #{item.Id} {item.Title}");
                break;

            case "list":
                if (tasks.Count == 0)
                {
                    Console.WriteLine("Список пуст");
                    break;
                }

                var ids = new List<int>(tasks.Keys);
                ids.Sort();
                foreach (int id in ids)
                {
                    var task = tasks[id];
                    string status = task.IsDone ? "[x]" : "[ ]";
                    Console.WriteLine($"#{id} {status} {task.Title}");
                }
                break;

            case "done":
                if (!TryReadId(argument, out int doneId))
                    break;

                if (TodoStore.IsDone(doneId))
                {
                    Console.WriteLine($"Задача #{doneId} уже выполнена");
                    break;
                }

                if (TodoStore.Complete(doneId))
                {
                    TodoStore.Save();
                    Console.WriteLine($"Готово: #{doneId}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: задача #{doneId} не найдена");
                }
                break;

            case "undo":
                if (!TryReadId(argument, out int undoId))
                    break;

                if (TodoStore.Undo(undoId))
                {
                    TodoStore.Save();
                    Console.WriteLine($"Снова в работе: #{undoId}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: задача #{undoId} не найдена");
                }
                break;

            case "edit":
                if (!InputParser.TryParseIdAndText(argument, out int editId, out string newText))
                {
                    Console.WriteLine("Ошибка: используйте формат 'edit <id> <новый текст>'.");
                    break;
                }

                string cleanNewText = newText.Trim();
                if (cleanNewText.Length > TodoStore.MaxTitleLength)
                {
                    Console.WriteLine($"Ошибка: текст длиннее {TodoStore.MaxTitleLength} символов");
                    break;
                }

                if (!TodoStore.Exists(editId))
                {
                    Console.WriteLine($"Ошибка: задача #{editId} не найдена");
                    break;
                }

                if (TodoStore.Edit(editId, cleanNewText))
                {
                    TodoStore.Save();
                    Console.WriteLine($"Изменено: #{editId} {cleanNewText}");
                }
                else
                {
                    Console.WriteLine("Текст не изменился");
                }
                break;

            case "remove":
                if (!TryReadId(argument, out int removeId))
                    break;

                if (TodoStore.Remove(removeId))
                {
                    TodoStore.Save();
                    Console.WriteLine($"Удалено: #{removeId}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: задача #{removeId} не найдена");
                }
                break;

            case "help":
                PrintHelp();
                break;

            case "stats":
                int total = tasks.Count;
                int completed = tasks.Values.Count(t => t.IsDone);
                int active = total - completed;
                Console.WriteLine($"Всего: {total}, выполнено: {completed}, осталось: {active}");
                break;

            case "exit":
                Console.WriteLine("Пока!");
                return;

            case "":
                break;

            default:
                Console.WriteLine($"Неизвестная команда: {command}. Введите help");
                break;
        }

}

static void PrintHelp()
{
    Console.WriteLine("Доступные команды:");
    Console.WriteLine("  add <текст>         — добавить задачу");
    Console.WriteLine("  list                — показать все задачи");
    Console.WriteLine("  done <id>           — отметить выполненной");
    Console.WriteLine("  undo <id>           — снять отметку выполнения");
    Console.WriteLine("  edit <id> <текст>   — изменить текст задачи");
    Console.WriteLine("  remove <id>         — удалить задачу");
    Console.WriteLine("  stats               — показать статистику");
    Console.WriteLine("  exit                — выйти из программы");
}


static bool TryReadId(string argument, out int id)
{
    id = 0;

    if (string.IsNullOrWhiteSpace(argument))
    {
        Console.WriteLine("Ошибка: укажите ID задачи.");
        return false;
    }

    if (!int.TryParse(argument, out id))
    {
        Console.WriteLine("Ошибка: ID должен быть целым числом.");
        return false;
    }

    if (id <= 0)
    {
        Console.WriteLine("Ошибка: ID должен быть больше нуля.");
        return false;
    }

    return true;
}