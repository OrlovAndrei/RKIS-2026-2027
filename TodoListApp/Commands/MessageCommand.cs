namespace TodoListApp.Commands;

public sealed class MessageCommand : ICommand
{
    public string Message { get; }

    public MessageCommand(string message)
    {
        Message = message;
    }

    public void Execute()
    {
        Console.WriteLine(Message);
    }
}
