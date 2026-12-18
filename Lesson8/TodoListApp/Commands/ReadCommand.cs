using System;

namespace TodoListApp.Commands
{
    public class ReadCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            Console.WriteLine(item.GetFullInfo());
        }
    }
}
