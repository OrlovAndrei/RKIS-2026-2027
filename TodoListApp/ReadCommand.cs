using System;

namespace TodoListApp
{
    public class ReadCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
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
