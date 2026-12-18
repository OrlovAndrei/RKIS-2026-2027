namespace TodoList;
internal sealed class UpdateCommand : ChangeCommand
{
    public int Index { get; init; }
    public string Text { get; init; } = "";
    protected override bool Apply() { if (!AppInfo.Todos.Update(Index, Text)) { Console.WriteLine("Проверьте индекс и текст."); return false; } Console.WriteLine("Задача обновлена."); return true; }
}
