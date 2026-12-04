using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus Status { get; set; }
        public TodoList TodoList { get; set; }
        public string TodoFilePath { get; set; }

        public void Execute()
        {
            if (TodoList == null)
                return;

            if (!TodoList.SetStatus(Index, Status))
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(TodoFilePath))
                FileManager.SaveTodos(TodoList, TodoFilePath);

            TodoItem item = TodoList.GetItem(Index);
            Console.WriteLine($"Статус задачи {Index} изменён на: {item.GetStatusText()}.");
        }
    }
}
