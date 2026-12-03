using System;

namespace TodoListApp
{
    public class UnknownCommand : ICommand
    {
        public string ErrorMessage { get; set; }

        public UnknownCommand(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }

        public void Execute()
        {
            Console.WriteLine(ErrorMessage);
        }
    }
}
