using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }
        public string Text { get; set; } = string.Empty;

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Text))
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            item.UpdateText(Text.Trim());
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача {Index} обновлена: {Text.Trim()}");
        }
    }
}
