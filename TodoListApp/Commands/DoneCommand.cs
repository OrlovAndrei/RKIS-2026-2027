using System;

namespace TodoListApp
{
    public class DoneCommand : ICommand
    {
        public int Index { get; set; }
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

            item.MarkDone();
            if (!string.IsNullOrWhiteSpace(TodoFilePath))
                FileManager.SaveTodos(TodoList, TodoFilePath);

            Console.WriteLine($"Задача {Index} отмечена как выполненная.");
        }
    }
}

