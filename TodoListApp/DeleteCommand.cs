public class DeleteCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }
    public string FilePath { get; set; }
    public void Execute()
    {
        TodoList.Delete(Index);
        FileManager.SaveTodos(TodoList, FilePath);
    }
}