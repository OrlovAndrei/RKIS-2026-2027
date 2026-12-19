class DeleteCommand : ChangeCommand
{
    private TodoList Todos => AppInfo.Todos;
    public int Index { get; }

    public DeleteCommand(int index)
    {
        Index = index;
    }

    protected override void Apply()
    {
        Todos.Delete(Index);
    }

}
