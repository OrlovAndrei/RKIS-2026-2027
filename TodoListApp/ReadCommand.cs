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
            if (Index < 0 || Index >= TodoList.Count)
            {
                Console.WriteLine(TaskNotFoundMessage);
                return;
            }

            TodoItem item = TodoList[Index];

            Console.WriteLine(item.GetFullInfo());
        }
    }
}
