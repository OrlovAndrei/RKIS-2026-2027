namespace TodoListApp.Commands;

/// <summary>
/// Команда консольного приложения.
/// </summary>
public interface ICommand
{
    void Execute();

    void Unexecute();
}

/// <summary>
/// Команда, изменение которой можно отменить.
/// </summary>
public interface IUndoableCommand : ICommand
{
}