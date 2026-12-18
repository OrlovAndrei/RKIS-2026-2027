using System;

namespace TodoListApp.Commands
{
    public class ReadCommand : ICommand
    {
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = AppInfo.Todos[Index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            Console.WriteLine(item.GetFullInfo());
        }

        public void Unexecute()
        {
        }
    }
}
