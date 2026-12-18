public sealed class HelpCommand : RecordableCommand
{
    
    protected override void Perform()
    {
        Console.WriteLine("help | profile | add \"текст\" | add -m | view [-isda] | read <индекс> | status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed> | undo | redo | update <индекс> \"текст\" | delete <индекс> | exit");
    }
}
