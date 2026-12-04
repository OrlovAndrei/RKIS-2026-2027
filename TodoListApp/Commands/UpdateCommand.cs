using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string NewText { get; set; }
        public TodoList TodoList { get; set; }
        public string TodoFilePath { get; set; }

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

            string text = (NewText ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Новый текст не может быть пустым.");
                return;
            }

            item.UpdateText(text);
            if (!string.IsNullOrWhiteSpace(TodoFilePath))
                FileManager.SaveTodos(TodoList, TodoFilePath);

            Console.WriteLine($"Задача {Index} обновлена.");
        }
    }
}

