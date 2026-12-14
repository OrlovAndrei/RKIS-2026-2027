abstract class TaskCommand(TodoList todoList) : ICommand
{
    public TodoList TodoList { get; } = todoList;
    public abstract void Execute();
}

class AddCommand(TodoList todos, string text) : TaskCommand(todos)
{
    public string Text { get; } = text;
    public override void Execute() => TodoList.Add(new TodoItem(Text));
}

class DeleteCommand(TodoList todos, int index) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public override void Execute() => TodoList.Delete(Index);
}

class UpdateCommand(TodoList todos, int index, string text) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public string Text { get; } = text;
    public override void Execute() => TodoList[Index].UpdateText(Text);
}

class StatusCommand(TodoList todos, int index, TodoStatus status) : TaskCommand(todos)
{
    public int Index { get; } = index;
    public TodoStatus Status { get; } = status;
    public override void Execute() => TodoList.SetStatus(Index, Status);
}
