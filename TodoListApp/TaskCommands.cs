abstract class TaskCommand : ICommand
{
    protected TodoList TodoList => AppInfo.Todos;
    public abstract void Execute();
}

class AddCommand(string text) : TaskCommand
{
    public string Text { get; } = text;
    public override void Execute() => TodoList.Add(new TodoItem(Text));
}

class DeleteCommand(int index) : TaskCommand
{
    public int Index { get; } = index;
    public override void Execute() => TodoList.Delete(Index);
}

class UpdateCommand(int index, string text) : TaskCommand
{
    public int Index { get; } = index;
    public string Text { get; } = text;
    public override void Execute() => TodoList[Index].UpdateText(Text);
}

class StatusCommand(int index, TodoStatus status) : TaskCommand
{
    public int Index { get; } = index;
    public TodoStatus Status { get; } = status;
    public override void Execute() => TodoList.SetStatus(Index, Status);
}
