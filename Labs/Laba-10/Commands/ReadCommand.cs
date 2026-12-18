public sealed class ReadCommand : RecordableCommand
{
    
    public int Index { get; set; }
    protected override void Perform()
    {
        Console.WriteLine(AppInfo.Todos.GetItem(Index).GetFullInfo());
    }
}
