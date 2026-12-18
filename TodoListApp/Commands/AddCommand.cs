namespace TodoListApp;

public sealed class AddCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public required string FilePath { get; init; }
    public string Text { get; init; } = "";
    public bool Multiline { get; init; }

    public void Execute()
    {
        string text = Multiline ? CommandInput.ReadMultiline() : Text;
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException("Введите текст задачи.");
        Todos.Add(new TodoItem(text));
        FileManager.SaveTodos(Todos, FilePath);
    }
}
