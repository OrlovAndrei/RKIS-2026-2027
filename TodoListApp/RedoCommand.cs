using System;

namespace TodoListApp
{
    public class RedoCommand : CommandBase
    {
        public override void Execute()
        {
            if (AppInfo.RedoStack.Count == 0)
            {
                Console.WriteLine("Нечего повторять.");
                return;
            }

            ICommand command = AppInfo.RedoStack.Pop();
            command.Execute();
            AppInfo.UndoStack.Push(command);
            AppInfo.SaveTodos();
            Console.WriteLine("Действие повторено.");
        }
    }
}