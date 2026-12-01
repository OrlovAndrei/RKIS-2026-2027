using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            if (TodoList.GetItem(Index) == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            TodoList.Delete(Index);
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача {Index} удалена.");
        }
    }
}
