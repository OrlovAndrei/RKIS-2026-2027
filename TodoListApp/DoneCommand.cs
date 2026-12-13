using System;

namespace TodoListApp
{
    public class DoneCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int TaskIndex { get; set; }
        public string FilePath { get; set; } = "";

        public DoneCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoItem? item = TodoList.GetItem(TaskIndex);
            if (item == null)
            {
                Console.WriteLine("Задача с таким номером не найдена.");
                return;
            }
            item.MarkDone();
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(TodoList, FilePath);
            }
            Console.WriteLine($"Задача №{TaskIndex + 1} отмечена как выполненная.");
        }
    }
}
