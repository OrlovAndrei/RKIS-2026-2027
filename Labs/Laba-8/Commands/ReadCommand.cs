public sealed class ReadCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public void Execute()
    {
        Console.WriteLine(TodoList.GetItem(Index).GetFullInfo());
    }
}
