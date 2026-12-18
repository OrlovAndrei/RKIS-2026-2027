internal sealed class ErrorCommand : ICommand
{
    public required string Message { get; init; }

    public void Execute() => Console.WriteLine(Message);
}
