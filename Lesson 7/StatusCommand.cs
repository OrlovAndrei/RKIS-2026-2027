namespace TodoList;
internal sealed class StatusCommand : ChangeCommand
{
    public int Index { get; init; }
    public TodoStatus Status { get; init; }
    protected override bool Apply() { if (!AppInfo.Todos.SetStatus(Index, Status)) { Console.WriteLine("Неверный индекс."); return false; } Console.WriteLine("Статус изменён."); return true; }
}
