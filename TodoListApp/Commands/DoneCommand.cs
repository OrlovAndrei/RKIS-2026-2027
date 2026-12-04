using System;

namespace TodoListApp
{
    public class DoneCommand : ICommand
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
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            item.MarkDone();
            Console.WriteLine($"Задача {Index} отмечена как выполненная.");
        }
    }
}
