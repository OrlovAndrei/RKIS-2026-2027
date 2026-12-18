using System;

namespace TodoListApp.Commands
{
    public class DoneCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            if (TodoList.GetItem(Index) == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            TodoList.Done(Index);
            Console.WriteLine("Задача отмечена выполненной");
        }
    }
}
