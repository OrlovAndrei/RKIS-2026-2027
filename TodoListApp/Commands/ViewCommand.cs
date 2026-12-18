class ViewCommand : ICommand
{
    private TodoList Todos => AppInfo.Todos;
    public bool ShowIndex { get; }
    public bool ShowStatus { get; }
    public bool ShowDate { get; }

    public ViewCommand(bool showIndex, bool showStatus, bool showDate)
    {
        ShowIndex = showIndex;
        ShowStatus = showStatus;
        ShowDate = showDate;
    }

    public void Execute()
    {
        Todos.View(ShowIndex, ShowStatus, ShowDate);
    }

    public void Unexecute() { }
}
