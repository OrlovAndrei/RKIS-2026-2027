using System;

namespace TodoListApp
{
    public class DoneCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                return;
            }

            item.MarkDone();
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача {Index} отмечена выполненной.");
        }
    }
}
