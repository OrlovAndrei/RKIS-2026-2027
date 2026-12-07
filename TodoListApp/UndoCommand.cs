using System;

namespace TodoListApp
{
    public class UndoCommand : CommandBase
    {
        public override void Execute()
        {
            if (AppInfo.UndoStack.Count == 0)
            {
                Console.WriteLine("Нечего отменять.");
                return;
            }

            ICommand command = AppInfo.UndoStack.Pop();
            command.Unexecute();
            AppInfo.RedoStack.Push(command);
            AppInfo.SaveTodos();
            Console.WriteLine("Последнее действие отменено.");
        }
    }
}