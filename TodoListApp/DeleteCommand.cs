using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class DeleteCommand : CommandBase
    {
        private List<TodoItem> before;

        public int Index { get; set; }

        public override bool CanUndo => true;

        public override void Execute()
        {
            HasEffect = false;

            if (AppInfo.Todos.GetItem(Index) == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            before = AppInfo.Todos.CreateSnapshot();
            AppInfo.Todos.Delete(Index);
            AppInfo.SaveTodos();
            HasEffect = true;
            Console.WriteLine($"Задача {Index} удалена.");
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