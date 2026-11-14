namespace TodoListApp;

internal sealed class UpdateCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }
    public required string Text { get; init; }

    public void Execute()
    {
        if (TodoList.GetItem(Index) is not { } item)
        {
            Console.WriteLine("Нет задачи с таким индексом.");
            return;
        }

        item.UpdateText(Text);
        TodoList.Save();
        Console.WriteLine("Текст задачи изменён.");
    }
}
