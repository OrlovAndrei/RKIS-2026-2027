class DoneCommand : ICommand
{
    private TodoList Todos { get; }
    public int Index { get; }

    public DoneCommand(TodoList todoList, int index)
    {
        Todos = todoList;
        Index = index;
    }

    public void Execute()
    {
        Todos.Done(Index);
        FileManager.SaveTodos(Todos, FileManager.TodoPath);
    }

}
