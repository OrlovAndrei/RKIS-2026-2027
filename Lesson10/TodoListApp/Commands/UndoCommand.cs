using System;

namespace TodoListApp.Commands
{
    public class UndoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.UndoStack.Count == 0)
            {
                Console.WriteLine("Нечего отменять");
                return;
            }
            ICommand cmd = AppInfo.UndoStack.Pop();
            cmd.Unexecute();
            AppInfo.RedoStack.Push(cmd);
        }

        public void Unexecute()
        {
        }
    }
}
