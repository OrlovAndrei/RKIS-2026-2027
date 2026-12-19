class ReadCommand : ICommand
{
    private TodoList Todos => AppInfo.Todos;
    public int Index { get; }

    public ReadCommand(int index)
    {
        Index = index;
    }

    public void Execute()
    {
        Console.WriteLine(Todos.GetItem(Index).GetFullInfo());
    }

    public void Unexecute() { }
}
