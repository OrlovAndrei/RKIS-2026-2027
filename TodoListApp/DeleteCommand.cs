using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int TaskIndex { get; set; }
        public string FilePath { get; set; } = "";

        public DeleteCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            if (!TodoList.Delete(TaskIndex))
            {
                Console.WriteLine("Задача с таким номером не найдена.");
                return;
            }
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(TodoList, FilePath);
            }
            Console.WriteLine($"Задача №{TaskIndex + 1} успешно удалена.");
        }
    }
}
