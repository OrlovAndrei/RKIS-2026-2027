using System;

namespace TodoListApp.Commands;

/// <summary>
/// Повтор ранее отменённого действия.
/// </summary>
public class RedoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.RedoStack.Count == 0)
        {
            Console.WriteLine("Нечего повторять.");
            return;
        }

        ICommand command = AppInfo.RedoStack.Pop();
        command.Execute();
        AppInfo.UndoStack.Push(command);

        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);
        Console.WriteLine("Действие повторено.");
    }

    public void Unexecute()
    {
        // Повтор не участвует в стеке отмен.
    }
}