using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }
        public TodoStatus Status { get; set; }
        public string ErrorMessage { get; set; }

        public void Execute()
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                Console.WriteLine(ErrorMessage);
                return;
            }

            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            TodoList.SetStatus(Index, Status);
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача {Index}: статус изменён на \"{TodoItem.GetStatusText(Status)}\".");
        }
    }
}