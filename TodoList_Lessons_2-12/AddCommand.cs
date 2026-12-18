namespace TodoList;
internal sealed class AddCommand : ChangeCommand
{
    public string Text { get; init; } = "";
    public bool IsMultiline { get; init; }
    protected override bool Apply()
    {
        string text = Text;
        if (IsMultiline)
        {
            Console.WriteLine("Введите текст построчно, для завершения введите !end:");
            var lines = new List<string>(); string? line;
            while ((line = Console.ReadLine()) is not null && line != "!end") lines.Add(line);
            text = string.Join("\n", lines);
        }
        if (string.IsNullOrWhiteSpace(text)) { Console.WriteLine("Укажите текст задачи."); return false; }
        AppInfo.Todos.Add(new TodoItem(text)); Console.WriteLine("Задача добавлена."); return true;
    }
}
