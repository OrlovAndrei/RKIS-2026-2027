using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class UpdateCommand : CommandBase
    {
        private List<TodoItem> before;

        public int Index { get; set; }
        public string Text { get; set; } = string.Empty;

        public override bool CanUndo => true;

        public override void Execute()
        {
            HasEffect = false;

            if (AppInfo.Todos.GetItem(Index) == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Text))
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            before = AppInfo.Todos.CreateSnapshot();
            AppInfo.Todos.Update(Index, Text.Trim());
            AppInfo.SaveTodos();
            HasEffect = true;
            Console.WriteLine($"Задача {Index} обновлена: {Text.Trim()}");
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