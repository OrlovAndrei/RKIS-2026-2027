class UpdateCommand : ChangeCommand
{
    private TodoList Todos => AppInfo.Todos;
    public int Index { get; }
    public string Text { get; }

    public UpdateCommand(int index, string text)
    {
        Index = index;
        Text = text;
    }

    protected override void Apply()
    {
        Todos.GetItem(Index).UpdateText(Text);
    }

}
