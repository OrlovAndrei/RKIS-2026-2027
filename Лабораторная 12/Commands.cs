using TodoListApp.Models;
using TodoListApp.Services;

namespace TodoListApp.Commands;

public interface ICommand
{
    void Execute();
    void Unexecute();
}

public interface IStateChangingCommand : ICommand { }

public sealed class AddCommand : IStateChangingCommand
{
    private readonly string? _text;
    private readonly bool _multiline;
    private TodoItem? _addedItem;

    public AddCommand(string? text, bool multiline)
    {
        _text = text;
        _multiline = multiline;
    }

    public void Execute()
    {
        _addedItem ??= new TodoItem(_text ?? ReadText());
        AppInfo.CurrentTodos.Add(_addedItem);
        Console.WriteLine("Задача добавлена.");
    }

    private string ReadText()
    {
        if (!_multiline) return Console.ReadLine() ?? string.Empty;

        Console.WriteLine("Введите строки задачи. Для завершения введите !end:");
        var lines = new List<string>();
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null || line == "!end") break;
            lines.Add(line);
        }
        return string.Join("\n", lines);
    }

    public void Unexecute()
    {
        if (_addedItem is null) return;

        for (int i = 0; i < AppInfo.CurrentTodos.Count; i++)
        {
            if (ReferenceEquals(AppInfo.CurrentTodos[i], _addedItem))
            {
                AppInfo.CurrentTodos.Delete(i);
                break;
            }
        }
    }
}

public sealed class ViewCommand : ICommand
{
    private readonly bool _showIndex;
    private readonly bool _showStatus;
    private readonly bool _showDate;

    public ViewCommand(bool showIndex, bool showStatus, bool showDate)
    {
        _showIndex = showIndex;
        _showStatus = showStatus;
        _showDate = showDate;
    }

    public void Execute() => AppInfo.CurrentTodos.View(_showIndex, _showStatus, _showDate);
    public void Unexecute() { }
}

public sealed class ReadCommand : ICommand
{
    private readonly int _index;
    public ReadCommand(int index) => _index = index;
    public void Execute() => Console.WriteLine(AppInfo.CurrentTodos.GetItem(_index).GetFullInfo());
    public void Unexecute() { }
}

public sealed class DeleteCommand : IStateChangingCommand
{
    private readonly int _index;
    private TodoItem? _deletedItem;

    public DeleteCommand(int index) => _index = index;

    public void Execute()
    {
        _deletedItem = AppInfo.CurrentTodos.Delete(_index);
        Console.WriteLine("Задача удалена.");
    }

    public void Unexecute()
    {
        if (_deletedItem is not null)
            AppInfo.CurrentTodos.Insert(Math.Min(_index, AppInfo.CurrentTodos.Count), _deletedItem);
    }
}

public sealed class UpdateCommand : IStateChangingCommand
{
    private readonly int _index;
    private readonly string _newText;
    private string? _oldText;
    private TodoStatus _oldStatus;
    private DateTime _oldDate;
    private bool _captured;

    public UpdateCommand(int index, string newText)
    {
        _index = index;
        _newText = newText;
    }

    public void Execute()
    {
        TodoItem item = AppInfo.CurrentTodos.GetItem(_index);
        if (!_captured)
        {
            _oldText = item.Text;
            _oldStatus = item.Status;
            _oldDate = item.LastUpdate;
            _captured = true;
        }

        AppInfo.CurrentTodos.Update(_index, _newText);
        Console.WriteLine("Задача обновлена.");
    }

    public void Unexecute()
    {
        if (_captured)
            AppInfo.CurrentTodos.Restore(_index, _oldText!, _oldStatus, _oldDate);
    }
}

public sealed class StatusCommand : IStateChangingCommand
{
    private readonly int _index;
    private readonly TodoStatus _newStatus;
    private TodoStatus _oldStatus;
    private DateTime _oldDate;
    private bool _captured;

    public StatusCommand(int index, TodoStatus status)
    {
        _index = index;
        _newStatus = status;
    }

    public void Execute()
    {
        TodoItem item = AppInfo.CurrentTodos.GetItem(_index);
        if (!_captured)
        {
            _oldStatus = item.Status;
            _oldDate = item.LastUpdate;
            _captured = true;
        }

        AppInfo.CurrentTodos.SetStatus(_index, _newStatus);
        Console.WriteLine("Статус изменён.");
    }

    public void Unexecute()
    {
        if (_captured)
        {
            TodoItem item = AppInfo.CurrentTodos.GetItem(_index);
            AppInfo.CurrentTodos.Restore(_index, item.Text, _oldStatus, _oldDate);
        }
    }
}

public sealed class ProfileCommand : ICommand
{
    private readonly bool _logout;
    public ProfileCommand(bool logout) => _logout = logout;

    public void Execute()
    {
        if (_logout)
        {
            AppInfo.CurrentProfileId = null;
            Console.WriteLine("Вы вышли из профиля.");
            return;
        }

        Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }

    public void Unexecute() { }
}

public sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("add [текст] [--multiline|-m] — добавить задачу");
        Console.WriteLine("view [-i] [-s] [-d] [-a] — показать задачи");
        Console.WriteLine("read <индекс> — показать полную информацию о задаче");
        Console.WriteLine("update <индекс> \"новый текст\" — изменить задачу");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("status <индекс> <статус> — изменить статус задачи");
        Console.WriteLine("profile — показать профиль; profile --out или -o — выйти из профиля");
        Console.WriteLine("undo — отменить; redo — повторить; help — помощь; exit — выход");
    }

    public void Unexecute() { }
}

public sealed class UndoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.UndoStack.Count == 0)
        {
            Console.WriteLine("Нечего отменять.");
            return;
        }

        ICommand command = AppInfo.UndoStack.Pop();
        command.Unexecute();
        AppInfo.RedoStack.Push(command);
        Console.WriteLine("Последнее действие отменено.");
    }

    public void Unexecute() { }
}

public sealed class RedoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.RedoStack.Count == 0)
        {
            Console.WriteLine("Нечего повторять.");
            return;
        }

        ICommand command = AppInfo.RedoStack.Pop();
        command.Execute();
        AppInfo.UndoStack.Push(command);
        Console.WriteLine("Действие повторено.");
    }

    public void Unexecute() { }
}

public sealed class ExitCommand : ICommand
{
    public void Execute() => Program.IsRunning = false;
    public void Unexecute() { }
}
