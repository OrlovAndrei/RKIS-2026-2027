using System;

namespace TodoListApp
{
    public class ExitCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Выход из программы.");
        }

        public void Unexecute()
        {
        }
    }
}

