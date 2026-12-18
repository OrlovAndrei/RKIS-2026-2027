namespace TodoList;
internal sealed class ReadCommand : ICommand
{
    public int Index { get; init; }
    public void Execute() { if (Index < 0 || Index >= AppInfo.Todos.Count) Console.WriteLine("Неверный индекс."); else Console.WriteLine(AppInfo.Todos[Index].GetFullInfo()); }
}
