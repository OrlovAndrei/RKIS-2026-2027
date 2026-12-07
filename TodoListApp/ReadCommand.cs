using System;

namespace TodoListApp
{
    internal class ReadCommand : ICommand
    {
        private const string TaskNotFoundMessage = "Ошибка. Задачи с таким индексом нет.";

        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine(TaskNotFoundMessage);
                return;
            }

            Console.WriteLine(item.GetFullInfo());
        }
    }
}
