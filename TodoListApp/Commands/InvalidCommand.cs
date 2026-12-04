using System;

namespace TodoListApp
{
    public class InvalidCommand : ICommand
    {
        public string Message { get; set; }

        public void Execute()
        {
            if (!string.IsNullOrWhiteSpace(Message))
            {
                Console.WriteLine(Message);
            }
        }

        public void Unexecute()
        {
        }
    }
}

