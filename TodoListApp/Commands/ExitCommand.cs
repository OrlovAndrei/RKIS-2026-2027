internal sealed class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До свидания!");
}
