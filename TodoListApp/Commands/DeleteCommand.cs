using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }
        public string TodoFilePath { get; set; }

        public void Execute()
        {
            if (TodoList == null)
                return;

            if (!TodoList.Delete(Index))
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(TodoFilePath))
                FileManager.SaveTodos(TodoList, TodoFilePath);

            Console.WriteLine($"Задача {Index} удалена.");
        }
    }
}

