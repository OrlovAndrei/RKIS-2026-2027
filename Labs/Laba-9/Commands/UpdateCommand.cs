public sealed class UpdateCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public string Text { get; set; } = "";
    public void Execute()
    {
        TodoList.GetItem(Index).UpdateText(Text);
        Console.WriteLine("Задача обновлена.");
        FileManager.SaveTodos(TodoList, Program.TodoPath);
    }
}
