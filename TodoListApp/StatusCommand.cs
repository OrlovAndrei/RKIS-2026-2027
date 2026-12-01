using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class StatusCommand : CommandBase
    {
        private List<TodoItem> before;

        public int Index { get; set; }
        public TodoStatus Status { get; set; }
        public string ErrorMessage { get; set; }

        public override bool CanUndo => true;

        public override void Execute()
        {
            HasEffect = false;

            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                Console.WriteLine(ErrorMessage);
                return;
            }

            if (AppInfo.Todos.GetItem(Index) == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            before = AppInfo.Todos.CreateSnapshot();
            AppInfo.Todos.SetStatus(Index, Status);
            AppInfo.SaveTodos();
            HasEffect = true;
            Console.WriteLine($"Задача {Index}: статус изменён на \"{TodoItem.GetStatusText(Status)}\".");
        }

        public override void Unexecute()
        {
            if (before == null)
            {
                return;
            }

            AppInfo.Todos.RestoreSnapshot(before);
            AppInfo.SaveTodos();
            HasEffect = false;
        }
    }
}