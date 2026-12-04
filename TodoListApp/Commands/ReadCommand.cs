using System;

namespace TodoListApp
{
    public class ReadCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            if (TodoList == null)
                return;

            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи: read <индекс>");
                return;
            }

            Console.WriteLine($"Задача #{Index}:");
            Console.WriteLine(item.GetFullInfo());
        }
    }
}
