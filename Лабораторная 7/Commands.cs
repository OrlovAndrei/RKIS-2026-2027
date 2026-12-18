using TodoListApp.Models;
using TodoListApp.Services;

namespace TodoListApp.Commands;

public interface ICommand
{
    void Execute();
    void Unexecute();
}

public interface IStateChangingCommand : ICommand { }

internal static class CommandStorage
{
    public static void Save() => Program.SaveData();
}

public sealed class AddCommand : IStateChangingCommand
{
    public string? Text { get; }
    public bool Multiline { get; }
    private TodoItem? _addedItem;

    public AddCommand(string? text, bool multiline) { Text = text; Multiline = multiline; }

    public void Execute()
    {
        _addedItem ??= new TodoItem(Text ?? ReadText());
        AppInfo.Todos.Add(_addedItem);
        CommandStorage.Save();
        Console.WriteLine("Задача добавлена.");
    }

    private string ReadText()
    {
        if (!Multiline) return Console.ReadLine() ?? string.Empty;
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
        int index = -1;
        for (int i = 0; i < AppInfo.Todos.Count; i++)
            if (ReferenceEquals(AppInfo.Todos[i], _addedItem)) { index = i; break; }
        if (index >= 0) AppInfo.Todos.Delete(index);
        CommandStorage.Save();
    }
}

public sealed class ViewCommand : ICommand
{
    public bool ShowIndex { get; }
    public bool ShowStatus { get; }
    public bool ShowDate { get; }
    public ViewCommand(bool showIndex, bool showStatus, bool showDate)
    { ShowIndex = showIndex; ShowStatus = showStatus; ShowDate = showDate; }
    public void Execute() => AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
    public void Unexecute() { }
}

public sealed class ReadCommand : ICommand
{
    public int Index { get; }
    public ReadCommand(int index) => Index = index;
    public void Execute() => Console.WriteLine(AppInfo.Todos.GetItem(Index).GetFullInfo());
    public void Unexecute() { }
}

public sealed class DeleteCommand : IStateChangingCommand
{
    public int Index { get; }
    private TodoItem? _deletedItem;
    public DeleteCommand(int index) => Index = index;
    public void Execute()
    {
        _deletedItem = AppInfo.Todos.Delete(Index);
        CommandStorage.Save();
        Console.WriteLine("Задача удалена.");
    }
    public void Unexecute()
    {
        if (_deletedItem is null) return;
        AppInfo.Todos.Insert(Math.Min(Index, AppInfo.Todos.Count), _deletedItem);
        CommandStorage.Save();
    }
}

public sealed class UpdateCommand : IStateChangingCommand
{
    public int Index { get; }
    public string NewText { get; }
    private string? _oldText;
    private TodoStatus _oldStatus;
    private DateTime _oldDate;
    public UpdateCommand(int index, string newText) { Index = index; NewText = newText; }
    public void Execute()
    {
        TodoItem item = AppInfo.Todos.GetItem(Index);
        _oldText ??= item.Text;
        _oldStatus = item.Status;
        _oldDate = item.LastUpdate;
        item.UpdateText(NewText);
        CommandStorage.Save();
        Console.WriteLine("Задача обновлена.");
    }
    public void Unexecute()
    {
        if (_oldText is null) return;
        AppInfo.Todos.GetItem(Index).Restore(_oldText, _oldStatus, _oldDate);
        CommandStorage.Save();
    }
}

public sealed class StatusCommand : IStateChangingCommand
{
    public int Index { get; }
    public TodoStatus NewStatus { get; }
    private TodoStatus _oldStatus;
    private DateTime _oldDate;
    private bool _captured;
    public StatusCommand(int index, TodoStatus status) { Index = index; NewStatus = status; }
    public void Execute()
    {
        TodoItem item = AppInfo.Todos.GetItem(Index);
        if (!_captured) { _oldStatus = item.Status; _oldDate = item.LastUpdate; _captured = true; }
        item.SetStatus(NewStatus);
        CommandStorage.Save();
        Console.WriteLine("Статус изменён.");
    }
    public void Unexecute()
    {
        if (!_captured) return;
        TodoItem item = AppInfo.Todos.GetItem(Index);
        item.Restore(item.Text, _oldStatus, _oldDate);
        CommandStorage.Save();
    }
}

public sealed class ProfileCommand : ICommand
{
    public void Execute() => Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    public void Unexecute() { }
}

public sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("add [текст] [--multiline|-m] — добавить задачу; в многострочном режиме завершите ввод !end");
        Console.WriteLine("view [-i] [-s] [-d] [-a] — показать задачи (индекс, статус, дату или всё)");
        Console.WriteLine("Примеры флагов: view -is, view --all, add -m.");
        Console.WriteLine("read <idx> — показать полную информацию о задаче");
        Console.WriteLine("update <idx> \"новый текст\" — изменить задачу");
        Console.WriteLine("delete <idx> — удалить задачу");
        Console.WriteLine("status <idx> <NotStarted|InProgress|Completed|Postponed|Failed> — изменить статус");
        Console.WriteLine("profile — показать профиль; undo — отменить; redo — повторить; help — помощь; exit — выход");
    }
    public void Unexecute() { }
}

public sealed class UndoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.UndoStack.Count == 0) { Console.WriteLine("Нечего отменять."); return; }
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
        if (AppInfo.RedoStack.Count == 0) { Console.WriteLine("Нечего повторять."); return; }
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
