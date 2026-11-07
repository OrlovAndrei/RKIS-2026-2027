namespace TodoListApp;

internal sealed class MessageCommand(string? message = null) : ICommand
{
    public void Execute()
    {
        if (message is not null)
            Console.WriteLine(message);
    }
}
