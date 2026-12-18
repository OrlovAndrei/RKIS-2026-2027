namespace TodoListApp;

public sealed class UpdateCommand : ICommand
{
    private string previousText = "";
    private DateTime previousDate;
    private DateTime? updateDate;

    public int Index { get; init; }
    public required string Text { get; init; }
    public bool ChangesState => true;

    public void Execute()
    {
        TodoList todos = AppInfo.Todos;
        TodoItem item = todos[Index];
        previousText = item.Text;
        previousDate = item.LastUpdate;
        updateDate ??= DateTime.Now;
        todos.Update(Index, Text, updateDate);
    }

    public void Unexecute() => AppInfo.Todos.Update(Index, previousText, previousDate);
}
