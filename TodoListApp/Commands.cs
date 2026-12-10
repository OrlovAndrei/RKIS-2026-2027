internal interface ICommand
{
    void Execute();
    void Unexecute() { }
}

internal sealed class ViewCommand(bool index, bool status, bool date) : ICommand
{
    public bool ShowIndex { get; } = index;
    public bool ShowStatus { get; } = status;
    public bool ShowDate { get; } = date;

    public void Execute() => AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
}

internal sealed class ReadCommand(int index) : ICommand
{
    public int Index { get; } = index;
    public void Execute() => Console.WriteLine(AppInfo.Todos[Index].GetFullInfo());
}

internal sealed class ProfileCommand(bool signOut) : ICommand
{
    public bool SignOut { get; } = signOut;

    public void Execute()
    {
        if (SignOut)
            AppInfo.EndSession();
        else
            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }
}

internal sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("""
            help                            Справка
            profile                         Показать профиль
            profile -o | --out              Выйти из профиля
            add "текст"                    Добавить задачу
            add -m | --multiline            Ввести несколько строк до !end
            view [-isda]                    Показать список задач
            read <индекс>                   Показать полную задачу
            status <индекс> <статус>        NotStarted, InProgress, Completed, Postponed, Failed
            update <индекс> "новый текст"   Изменить текст
            delete <индекс>                 Удалить задачу
            undo                            Отменить изменение
            redo                            Повторить изменение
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
