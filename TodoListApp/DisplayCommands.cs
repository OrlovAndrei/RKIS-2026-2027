class ViewCommand(TodoList todos, ViewOptions flags) : TaskCommand(todos)
{
    public bool ShowIndex { get; } = flags.Index;
    public bool ShowStatus { get; } = flags.Status;
    public bool ShowDate { get; } = flags.Date;
    public override void Execute() => TodoList.View(ShowIndex, ShowStatus, ShowDate);
}

class ReadCommand(TodoList todos, int index) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public override void Execute() => Console.WriteLine(TodoList[Index].GetFullInfo());
}

class ProfileCommand(Profile profile) : ICommand
{
    public Profile Profile { get; } = profile;
    public void Execute() => Console.WriteLine(Profile.GetInfo());
}

class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До встречи!");
}

class HelpCommand : ICommand
{
    public void Execute() => Console.WriteLine("""
        help — справка, profile — профиль, exit — выход
        add <текст> — добавить задачу, add -m или --multiline — ввод до !end
        view — таблица, --index (-i), --status (-s), --update-date (-d), --all (-a)
        read <индекс> — подробности
        status <индекс> <статус> — NotStarted, InProgress, Completed, Postponed, Failed
        update <индекс> <текст> — изменить, delete <индекс> — удалить
        """);
}
