public sealed class StatusCommand : RecordableCommand
{
    
    public int Index { get; set; }
    public TodoStatus Status { get; set; }
    protected override void Perform()
    {
        AppInfo.Todos.SetStatus(Index, Status);
        Console.WriteLine("Статус обновлён.");
    }
}
