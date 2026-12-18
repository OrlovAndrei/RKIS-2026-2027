namespace TodoList;
internal sealed class HelpCommand : ICommand
{
    public void Execute() => Console.WriteLine("help — помощь\nprofile — текущий профиль; profile --out (-o) — выход\nadd \"текст\"; add --multiline (-m) — ввод до !end\nview — список (индекс, текст, статус, дата)\nread <индекс>; update <индекс> \"текст\"; delete <индекс>\nstatus <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>\nundo; redo; exit");
}
