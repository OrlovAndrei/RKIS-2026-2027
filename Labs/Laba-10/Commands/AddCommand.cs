public sealed class AddCommand : RecordableCommand
{
    
    public string? Text { get; set; }
    public bool Multiline { get; set; }
    protected override void Perform()
    {
        string content = Text ??= Multiline ? CommandParser.ReadMultiline() : throw new ArgumentException("Пустая задача.");
        AppInfo.Todos.Add(new TodoItem(content));
        Console.WriteLine("Задача добавлена.");
    }
}
