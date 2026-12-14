abstract class TaskCommand : ICommand
{
    protected static TodoList Todos => AppInfo.Todos;
    public abstract void Execute();
    public abstract void Unexecute();
}

class AddCommand(string text) : TaskCommand
{
    private readonly TodoItem item = new(text);
    public string Text => item.Text;
    public override void Execute() => Todos.Add(item);
    public override void Unexecute() => Todos.Delete(Todos.Count - 1);
}

class DeleteCommand(int index) : TaskCommand
{
    public int Index { get; } = index;
    private TodoItem removed = null!;

    public override void Execute()
    {
        removed = Todos[Index];
        Todos.Delete(Index);
    }

    public override void Unexecute() => Todos.Insert(Index, removed);
}

class UpdateCommand(int index, string text) : TaskCommand
{
    public int Index { get; } = index;
    public string Text { get; } = text;
    private readonly DateTime editTime = DateTime.Now;
    private string previousText = "";
    private DateTime previousTime;

    public override void Execute()
    {
        previousText = Todos[Index].Text;
        previousTime = Todos[Index].LastUpdate;
        Todos.Update(Index, Text, editTime);
    }

    public override void Unexecute() => Todos.Update(Index, previousText, previousTime);
}

class StatusCommand(int index, TodoStatus status) : TaskCommand
{
    public int Index { get; } = index;
    public TodoStatus Status { get; } = status;
    private readonly DateTime editTime = DateTime.Now;
    private TodoStatus previousStatus;
    private DateTime previousTime;

    public override void Execute()
    {
        previousStatus = Todos[Index].Status;
        previousTime = Todos[Index].LastUpdate;
        Todos.SetStatus(Index, Status, editTime);
    }

    public override void Unexecute() => Todos.SetStatus(Index, previousStatus, previousTime);
}
