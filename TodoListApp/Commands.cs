internal interface ICommand
{
    void Execute();
}

internal abstract class TaskCommand(TodoList todos) : ICommand
{
    public TodoList Todos { get; } = todos;
    public abstract void Execute();
}

internal sealed class AddCommand(TodoList todos, string? text, bool multiline) : TaskCommand(todos)
{
    public string? Text { get; } = text;
    public bool Multiline { get; } = multiline;

    public override void Execute()
    {
        string? value = Multiline ? Syntax.ReadMultiline() : Text;
        if (value is null)
        {
            Console.WriteLine("Задача не добавлена. Формат: add \"текст\" или add -m.");
            return;
        }

        Todos.Add(new TodoItem(value));
    }
}

internal sealed class ViewCommand(TodoList todos, bool index, bool status, bool date) : TaskCommand(todos)
{
    public bool ShowIndex { get; } = index;
    public bool ShowStatus { get; } = status;
    public bool ShowDate { get; } = date;

    public override void Execute() => Todos.View(ShowIndex, ShowStatus, ShowDate);
}

internal sealed class ReadCommand(TodoList todos, int index) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public override void Execute() => Console.WriteLine(Todos.GetItem(Index).GetFullInfo());
}

internal sealed class DoneCommand(TodoList todos, int index) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public override void Execute() => Todos.GetItem(Index).MarkDone();
}

internal sealed class DeleteCommand(TodoList todos, int index) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public override void Execute() => Todos.Delete(Index);
}

internal sealed class UpdateCommand(TodoList todos, int index, string text) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public string Text { get; } = text;
    public override void Execute() => Todos.GetItem(Index).UpdateText(Text);
}

internal sealed class ProfileCommand(Profile profile) : ICommand
{
    public Profile Profile { get; } = profile;
    public void Execute() => Console.WriteLine(Profile.GetInfo());
}

internal sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("""
            help                            Справка
            profile                         Показать профиль
            add "текст"                    Добавить задачу
            add -m | --multiline            Ввести несколько строк до !end
            view [-isda]                    Показать список задач
            read <индекс>                   Показать полную задачу
            done <индекс>                   Отметить задачу выполненной
            update <индекс> "новый текст"   Изменить текст
            delete <индекс>                 Удалить задачу
            exit                            Выйти
            """);
    }
}

internal sealed class ExitCommand : ICommand
{
    public bool Requested { get; private set; }
    public void Execute() => Requested = true;
}

internal sealed class MessageCommand(string message) : ICommand
{
    public void Execute() => Console.WriteLine(message);
}
