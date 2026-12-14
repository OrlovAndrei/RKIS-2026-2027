
using System;

namespace TodoListApp
{
    public class RedoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.RedoStack.Count == 0)
            {
                Console.WriteLine("Нет действий для повтора.");
                return;
            }

            ICommand command = AppInfo.RedoStack.Pop();

            command.Execute();

            AppInfo.UndoStack.Push(command);
        }

        public void Unexecute()
        {
            // Команду повтора нельзя отменить.
        }
    }
}
