class DeleteCommand : ICommand
{
    private TodoList Todos { get; }
    public int Index { get; }

    public DeleteCommand(TodoList todoList, int index)
    {
        Todos = todoList;
        Index = index;
    }

    public void Execute()
    {
        Todos.Delete(Index);
        FileManager.SaveTodos(Todos, FileManager.TodoPath);
    }

}
