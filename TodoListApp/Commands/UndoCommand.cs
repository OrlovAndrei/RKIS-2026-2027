using System;

namespace TodoListApp.Commands;

/// <summary>
/// Отмена последнего изменяющего действия.
/// </summary>
public class UndoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.UndoStack.Count == 0)
        {
            Console.WriteLine("Нечего отменять.");
            return;
        }

        ICommand command = AppInfo.UndoStack.Pop();
        command.Unexecute();
        AppInfo.RedoStack.Push(command);

        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);
        Console.WriteLine("Последнее действие отменено.");
    }

    public void Unexecute()
    {
        // Сама отмена не участвует в стеке отмен.
    }
}