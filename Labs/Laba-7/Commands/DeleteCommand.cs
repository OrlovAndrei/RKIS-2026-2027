public sealed class DeleteCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public void Execute()
    {
        TodoList.Delete(Index);
        Console.WriteLine("Задача удалена.");
    }
}
