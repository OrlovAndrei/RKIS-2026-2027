internal sealed class DoneCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item is null)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        item.MarkDone();
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача сделана.");
    }
}
