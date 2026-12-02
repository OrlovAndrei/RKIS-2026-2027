using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int TaskIndex { get; set; }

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
            Console.WriteLine($"Задача №{TaskIndex + 1} успешно удалена.");
        }
    }
}
