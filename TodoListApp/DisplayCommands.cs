class ViewCommand(ViewOptions flags) : ICommand
{
    public bool ShowIndex { get; } = flags.Index;
    public bool ShowStatus { get; } = flags.Status;
    public bool ShowDate { get; } = flags.Date;
    public void Execute() => AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
}

class ReadCommand(int index) : ICommand
{
    public int Index { get; } = index;
    public void Execute() => Console.WriteLine(AppInfo.Todos[Index].GetFullInfo());
}

class ProfileCommand(bool signOut) : ICommand
{
    public bool SignOut { get; } = signOut;
    public void Execute()
    {
        if (SignOut) AppInfo.SignOut();
        else Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }
}

class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До встречи!");
}

class HelpCommand : ICommand
{
    public void Execute() => Console.WriteLine("""
        help — справка, profile — профиль, profile --out (-o) — сменить профиль, exit — выход
        add <текст> — добавить задачу, add -m или --multiline — ввод до !end
        view — таблица, --index (-i), --status (-s), --update-date (-d), --all (-a)
        undo — отменить изменение, redo — повторить
        read <индекс> — подробности
        status <индекс> <статус> — NotStarted, InProgress, Completed, Postponed, Failed
        update <индекс> <текст> — изменить, delete <индекс> — удалить
        """);
}
