class ReadCommand : ICommand
{
    private TodoList Todos { get; }
    public int Index { get; }

    public ReadCommand(TodoList todoList, int index)
    {
        Todos = todoList;
        Index = index;
    }

    public void Execute()
    {
        Console.WriteLine(Todos.GetItem(Index).GetFullInfo());
    }

}
