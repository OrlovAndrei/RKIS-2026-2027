internal abstract class EditCommand : ICommand
{
    protected TodoList Todos => AppInfo.Todos;
    public bool HasChanges { get; private set; }

    public void Execute() => HasChanges = ExecuteEdit();
    protected abstract bool ExecuteEdit();
    public abstract void Unexecute();
}

internal sealed class AddCommand(string? text, bool multiline) : EditCommand
{
    private TodoItem? item;
    private int index;

    public string? Text { get; } = text;
    public bool Multiline { get; } = multiline;

    protected override bool ExecuteEdit()
    {
        if (item is null)
        {
            string? value = Multiline ? Syntax.ReadMultiline() : Text;
            if (value is null)
            {
                Console.WriteLine("Задача не добавлена. Формат: add \"текст\" или add -m.");
                return false;
            }

            item = new TodoItem(value);
            index = Todos.Count;
            Todos.Add(item.Copy());
        }
        else
            Todos.Insert(index, item.Copy());

        return true;
    }

    public override void Unexecute() => Todos.Delete(index);
}

internal sealed class DeleteCommand(int index) : EditCommand
{
    private TodoItem? removed;
    public int Index { get; } = index;

    protected override bool ExecuteEdit()
    {
        removed = Todos[Index].Copy();
        Todos.Delete(Index);
        return true;
    }

    public override void Unexecute() => Todos.Insert(Index, removed!.Copy());
}

internal abstract class ChangeTodoCommand(int index) : EditCommand
{
    private TodoItem? before;
    private TodoItem? after;
    public int Index { get; } = index;

    protected abstract void Change();
    protected abstract bool IsStatusChange { get; }

    protected override bool ExecuteEdit()
    {
        if (after is not null)
        {
            Todos.Restore(Index, after, IsStatusChange);
            return true;
        }

        before = Todos[Index].Copy();
        Change();
        after = Todos[Index].Copy();
        return true;
    }

    public override void Unexecute() => Todos.Restore(Index, before!, IsStatusChange);
}

internal sealed class UpdateCommand(int index, string text) : ChangeTodoCommand(index)
{
    public string Text { get; } = text;
    protected override bool IsStatusChange => false;
    protected override void Change() => Todos.Update(Index, Text);
}

internal sealed class StatusCommand(int index, TodoStatus status) : ChangeTodoCommand(index)
{
    public TodoStatus Status { get; } = status;
    protected override bool IsStatusChange => true;
    protected override void Change() => Todos.SetStatus(Index, Status);
}
