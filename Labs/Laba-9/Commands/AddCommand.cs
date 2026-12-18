public sealed class AddCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public string? Text { get; set; }
    public bool Multiline { get; set; }
    public void Execute()
    {
        string content = Text ??= Multiline ? CommandParser.ReadMultiline() : throw new ArgumentException("Пустая задача.");
        TodoList.Add(new TodoItem(content));
        Console.WriteLine("Задача добавлена.");
        FileManager.SaveTodos(TodoList, Program.TodoPath);
    }
}
