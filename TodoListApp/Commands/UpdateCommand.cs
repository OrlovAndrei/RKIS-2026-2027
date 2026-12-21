namespace TodoListApp.Commands;

public sealed class UpdateCommand : ICommand
{
    public TodoList TodoList { get; }

    public int Index { get; }

    public string Text { get; }

    public UpdateCommand(TodoList todoList, int index, string text)
    {
        TodoList = todoList;
        Index = index;
        Text = text;
    }

    public void Execute()
    {
        if (Index < 0 || Index >= TodoList.Count)
        {
            Console.WriteLine("Задачи с таким индексом не существует.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            Console.WriteLine("Новый текст задачи не может быть пустым.");
            return;
        }

        TodoList[Index].UpdateText(Text);
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine($"Задача {Index} обновлена.");
    }
}
