using System;

namespace TodoList
{
    internal class DeleteCommand : ICommand
    {
        public TodoList? TodoList { get; set; }
        public int Index { get; set; } = -1;

        public void Execute()
        {
            if (TodoList is null || !TodoList.Delete(Index))
            {
                Console.WriteLine("Ошибка: не удалось удалить задачу (проверьте индекс).");
                return;
            }

            Console.WriteLine($"Задача {Index} удалена.");
        }
    }
}