namespace TodoListApp.Commands;

public sealed class DeleteCommand : ICommand
{
    public TodoList TodoList { get; }

    public int Index { get; }

    public DeleteCommand(TodoList todoList, int index)
    {
        TodoList = todoList;
        Index = index;
    }

    public void Execute()
    {
        if (Index < 0 || Index >= TodoList.Count)
        {
            Console.WriteLine("Задачи с таким индексом не существует.");
            return;
        }

        TodoList.Delete(Index);
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine($"Задача {Index} удалена.");
    }
}
