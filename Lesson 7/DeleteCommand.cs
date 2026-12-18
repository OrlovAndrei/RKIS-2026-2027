namespace TodoList;
internal sealed class DeleteCommand : ChangeCommand
{
    public int Index { get; init; }
    protected override bool Apply() { if (!AppInfo.Todos.Delete(Index)) { Console.WriteLine("Неверный индекс."); return false; } Console.WriteLine("Задача удалена."); return true; }
}
