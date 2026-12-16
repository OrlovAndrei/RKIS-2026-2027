namespace TodoListApp.Commands;

public sealed class ReadCommand : ICommand
{
    public TodoList TodoList { get; }

    public int Index { get; }

    public ReadCommand(TodoList todoList, int index)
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

        Console.WriteLine(TodoList[Index].GetFullInfo());
    }
}
