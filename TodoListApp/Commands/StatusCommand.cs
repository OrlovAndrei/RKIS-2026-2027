class StatusCommand : ICommand
{
    private TodoList Todos { get; }
    public int Index { get; }
    public TodoStatus Status { get; }

    public StatusCommand(TodoList todoList, int index, TodoStatus status)
    {
        Todos = todoList;
        Index = index;
        Status = status;
    }

    public void Execute()
    {
        Todos.SetStatus(Index, Status);
        FileManager.SaveTodos(Todos, FileManager.TodoPath);
    }

}
