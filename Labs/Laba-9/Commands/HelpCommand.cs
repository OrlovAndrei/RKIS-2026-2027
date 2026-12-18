public sealed class HelpCommand : ICommand
{
    
    public void Execute()
    {
        Console.WriteLine("help | profile | add \"текст\" | add -m | view [-isda] | read <индекс> | status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed> | update <индекс> \"текст\" | delete <индекс> | exit");
    }
}
