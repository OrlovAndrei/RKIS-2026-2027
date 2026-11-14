namespace TodoListApp;

internal sealed class DoneCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        if (TodoList.Done(Index))
        {
            TodoList.Save();
            Console.WriteLine("Задача отмечена выполненной.");
        }
        else
        {
            Console.WriteLine("Нет задачи с таким индексом.");
        }
    }
}
