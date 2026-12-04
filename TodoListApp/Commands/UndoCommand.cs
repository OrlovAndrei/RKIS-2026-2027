using System;

namespace TodoListApp
{
    public class UndoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.UndoStack == null || AppInfo.UndoStack.Count == 0)
            {
                Console.WriteLine("Нечего отменять.");
                return;
            }

            ICommand command = AppInfo.UndoStack.Pop();
            command.Unexecute();
            AppInfo.RedoStack.Push(command);
        }

        public void Unexecute()
        {
        }
    }
}

