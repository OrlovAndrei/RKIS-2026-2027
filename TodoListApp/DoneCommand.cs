using System;

namespace TodoListApp
{
    class DoneCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }

        public DoneCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoItem? item = TodoList.GetItem(Index - 1);

            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.MarkDone();

            Console.WriteLine("Задача выполнена!");
        }
    }
}