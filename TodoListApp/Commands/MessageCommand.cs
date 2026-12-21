namespace TodoListApp.Commands;

public sealed class MessageCommand : ICommand
{
    private readonly string _message;

    public MessageCommand(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        _message = message;
    }

    public void Execute() => Console.WriteLine(_message);
}
