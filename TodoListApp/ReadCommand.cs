using System;

namespace TodoListApp
{
    public class ReadCommand : CommandBase
    {
        public int Index { get; set; }

        public override void Execute()
        {
            TodoItem item = AppInfo.Todos.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            Console.WriteLine($"Задача {Index}");
            Console.WriteLine(item.GetFullInfo());
        }
    }
}