internal sealed class DeleteCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }

    public void Execute()
    {
        if (!TodoList.Delete(Index))
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача удалена.");
    }
}
