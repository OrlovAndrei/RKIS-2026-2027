using System;

class RedoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.RedoStack.Count == 0)
        {
            Console.WriteLine("Нечего возвращать.");
            return;
        }

        ICommand command = AppInfo.RedoStack.Pop();
        command.Execute();
        AppInfo.UndoStack.Push(command);
    }

    public void Unexecute()
    {
    }
}
