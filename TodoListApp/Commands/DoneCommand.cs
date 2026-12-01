namespace TodoListApp.Commands;

public sealed class DoneCommand : ICommand
{
    public TodoList TodoList { get; }

    public int Index { get; }

    public DoneCommand(TodoList todoList, int index)
    {
        TodoList = todoList;
        Index = index;
    }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item is null)
        {
            Console.WriteLine("Задачи с таким индексом не существует.");
            return;
        }

        item.MarkDone();
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine($"Задача {Index} отмечена выполненной.");
    }
}
