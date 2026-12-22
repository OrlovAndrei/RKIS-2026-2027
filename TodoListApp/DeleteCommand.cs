namespace TodoListApp;

internal sealed class DeleteCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        if (TodoList.Delete(Index))
        {
            TodoList.Save();
            Console.WriteLine("Задача удалена.");
        }
        else
        {
            Console.WriteLine("Нет задачи с таким индексом.");
        }
    }
}
