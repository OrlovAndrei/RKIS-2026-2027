
using System;

namespace TodoListApp
{
    public class UndoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.UndoStack.Count == 0)
            {
                Console.WriteLine("Нет действий для отмены.");
                return;
            }

            ICommand command = AppInfo.UndoStack.Pop();

            command.Unexecute();

            AppInfo.RedoStack.Push(command);
        }

        public void Unexecute()
        {
            // Команду отмены нельзя отменить.
        }
    }
}
