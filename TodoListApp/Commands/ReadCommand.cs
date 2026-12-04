using System;

namespace TodoListApp
{
    public class ReadCommand : ICommand
    {
        public int Index { get; set; }

        public void Execute()
        {
            if (AppInfo.Todos == null)
                return;

            TodoItem item = AppInfo.Todos.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи: read <индекс>");
                return;
            }

            Console.WriteLine($"Задача #{Index}:");
            Console.WriteLine(item.GetFullInfo());
        }

        public void Unexecute()
        {
        }
    }
}
