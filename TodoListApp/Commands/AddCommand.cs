internal sealed class AddCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool Multiline { get; init; }
    public string Text { get; init; } = "";

    public void Execute()
    {
        string? text = Multiline ? ConsoleInput.ReadMultiline() : Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Задача не добавлена. Нужен непустой текст и строка !end для окончания многострочного ввода.");
            return;
        }

        TodoList.Add(new TodoItem(text));
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача добавлена.");
    }
}
