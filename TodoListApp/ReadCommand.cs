using System;

namespace TodoListApp
{
    public class ReadCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int TaskIndex { get; set; }

        public ReadCommand(TodoList todoList)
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
            Console.WriteLine(item.GetFullInfo());
        }
    }
}
