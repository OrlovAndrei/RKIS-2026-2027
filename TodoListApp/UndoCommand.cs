using System;

namespace TodoListApp
{
    public class UndoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.UndoStack.Count == 0)
            {
                Console.WriteLine("Нечего отменять.");
                return;
            }
            ICommand cmd = AppInfo.UndoStack.Pop();
            cmd.Unexecute();
            AppInfo.RedoStack.Push(cmd);
            Console.WriteLine("Действие отменено.");
        }

        public void Unexecute() { }
    }
}