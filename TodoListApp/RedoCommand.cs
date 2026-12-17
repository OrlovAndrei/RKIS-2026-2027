using System;

namespace TodoListApp
{
    public class RedoCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.RedoStack.Count == 0)
            {
                Console.WriteLine("Нечего повторять.");
                return;
            }
            ICommand cmd = AppInfo.RedoStack.Pop();
            cmd.Execute();
            AppInfo.UndoStack.Push(cmd);
            Console.WriteLine("Действие повторено.");
        }

        public void Unexecute() { }
    }
}