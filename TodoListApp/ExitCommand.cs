using System;

namespace TodoListApp
{
    public class ExitCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine(
                "Завершение работы программы..."
            );
        }
    }
}