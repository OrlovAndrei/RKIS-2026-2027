using System;

namespace TodoList
{
    internal class ReadCommand : ICommand
    {
        public TodoList? TodoList { get; set; }
        public int Index { get; set; } = -1;

        public void Execute()
        {
            TodoItem? item = TodoList?.GetItem(Index);
            if (item is null)
            {
                Console.WriteLine("Ошибка: задача с таким индексом не найдена.");
                return;
            }

            Console.WriteLine($"Задача #{Index}");
            Console.WriteLine(item.GetFullInfo());
        }
    }
}