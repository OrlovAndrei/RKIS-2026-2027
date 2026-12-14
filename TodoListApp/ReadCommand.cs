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
            try
            {
                TodoItem item = TodoList[TaskIndex];
                Console.WriteLine(item.GetFullInfo());
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Задача с таким номером не найдена.");
            }
        }
    }
}
