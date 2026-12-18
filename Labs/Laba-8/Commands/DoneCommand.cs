public sealed class DoneCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public void Execute()
    {
        TodoList.GetItem(Index).MarkDone();
        Console.WriteLine("Задача выполнена.");
        FileManager.SaveTodos(TodoList, Program.TodoPath);
    }
}
