namespace TodoListApp
{
    internal class ErrorCommand : ICommand
    {
        public string Message { get; }

        public ErrorCommand(string message)
        {
            Message = message;
        }

        public void Execute()
        {
            Console.WriteLine(Message);
        }
    }
}
