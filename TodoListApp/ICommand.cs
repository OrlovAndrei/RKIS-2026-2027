namespace TodoListApp;

public interface ICommand
{
    bool CanUndo { get; }
    void Execute();
    void Unexecute();
}

public abstract class CommandBase : ICommand
{
    public virtual bool CanUndo => true;
    public abstract void Execute();
    public virtual void Unexecute() { }
}

public sealed class AddCommand : CommandBase
{
    private readonly string _text;
    private TodoItem? _item;
    public AddCommand(string text) => _text = text;
    public override void Execute() { _item ??= new TodoItem(_text); AppInfo.Todos.Add(_item); }
    public override void Unexecute() { if (_item is not null) { var index = AppInfo.Todos.Snapshot().ToList().IndexOf(_item); if (index >= 0) AppInfo.Todos.Delete(index); } }
}

public sealed class DeleteCommand : CommandBase
{
    private readonly int _index;
    private TodoItem? _item;
    public DeleteCommand(int index) => _index = index;
    public override void Execute() { _item = AppInfo.Todos.GetItem(_index); if (_item is not null) AppInfo.Todos.Delete(_index); }
    public override void Unexecute() { if (_item is not null) { var list = AppInfo.Todos.Snapshot().ToList(); list.Insert(Math.Min(_index, list.Count), _item); AppInfo.Todos = new TodoList(list); } }
}

public sealed class UpdateCommand : CommandBase
{
    private readonly int _index; private readonly string _text; private string? _oldText;
    public UpdateCommand(int index, string text) { _index = index; _text = text; }
    public override void Execute() { var item = AppInfo.Todos.GetItem(_index); if (item is not null) { _oldText ??= item.Text; AppInfo.Todos.Update(_index, _text); } }
    public override void Unexecute() { if (_oldText is not null) AppInfo.Todos.Update(_index, _oldText); }
}

public sealed class StatusCommand : CommandBase
{
    private readonly int _index; private readonly TodoStatus _status; private TodoStatus? _oldStatus;
    public StatusCommand(int index, TodoStatus status) { _index = index; _status = status; }
    public override void Execute() { var item = AppInfo.Todos.GetItem(_index); if (item is not null) { _oldStatus ??= item.Status; AppInfo.Todos.SetStatus(_index, _status); } }
    public override void Unexecute() { if (_oldStatus.HasValue) AppInfo.Todos.SetStatus(_index, _oldStatus.Value); }
}

public sealed class UndoCommand : CommandBase
{
    public override bool CanUndo => false;
    public override void Execute() { if (AppInfo.UndoStack.TryPop(out var command)) { command.Unexecute(); AppInfo.RedoStack.Push(command); } }
}

public sealed class RedoCommand : CommandBase
{
    public override bool CanUndo => false;
    public override void Execute() { if (AppInfo.RedoStack.TryPop(out var command)) { command.Execute(); AppInfo.UndoStack.Push(command); } }
}

public sealed class HelpCommand : CommandBase
{
    public override bool CanUndo => false;
    public override void Execute() => Console.WriteLine("help, profile, add \"текст\", add --multiline, view [-i/-s/-d/-a], read <idx>, update <idx> \"текст\", delete <idx>, status <idx> <status>, undo, redo, exit");
}
