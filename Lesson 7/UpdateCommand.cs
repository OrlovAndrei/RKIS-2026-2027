using System;

namespace TodoList
{
    internal class UpdateCommand : ICommand
    {
        public TodoList? TodoList { get; set; }
        public int Index { get; set; } = -1;
        public string Text { get; set; } = string.Empty;

        public void Execute()
        {
            TodoItem? item = TodoList?.GetItem(Index);
            if (item is null)
            {
                Console.WriteLine("Ошибка: задача с таким индексом не найдена.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Text))
            {
                Console.WriteLine("Ошибка: укажите новый текст задачи в кавычках.");
                return;
            }

            item.UpdateText(Text);
            Console.WriteLine($"Задача {Index} обновлена.");
        }
    }
}