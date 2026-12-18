public sealed class StatusCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public TodoStatus Status { get; set; }
    public void Execute()
    {
        TodoList.SetStatus(Index, Status);
        Console.WriteLine("Статус обновлён.");
        FileManager.SaveTodos(TodoList, Program.TodoPath);
    }
}
