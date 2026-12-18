namespace TodoListApp;

public sealed class AddCommand : ICommand
{
    private TodoItem? item;
    private int index;

    public string Text { get; init; } = "";
    public bool Multiline { get; init; }
    public bool ChangesState => true;

    public void Execute()
    {
        if (item is null)
        {
            string text = Multiline ? CommandInput.ReadMultiline() : Text;
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException("Введите текст задачи.");
            item = new TodoItem(text);
        }

        TodoItem addedItem = item;
        TodoList todos = AppInfo.Todos;
        index = todos.Count;
        AppInfo.ApplyTodoChange(() => todos.Add(addedItem), () => todos.Delete(index));
    }

    public void Unexecute()
    {
        TodoList todos = AppInfo.Todos;
        TodoItem addedItem = todos[index];
        AppInfo.ApplyTodoChange(() => todos.Delete(index), () => todos.Insert(index, addedItem));
    }
}
