internal sealed class UpdateCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }
    public required string Text { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item is null)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        item.UpdateText(Text);
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача обновлена.");
    }
}
