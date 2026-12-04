using System;

namespace TodoListApp
{
    public class RedoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.RedoStack == null || AppInfo.RedoStack.Count == 0)
            {
                Console.WriteLine("Нечего повторять.");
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
}

