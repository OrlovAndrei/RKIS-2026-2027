public sealed class DeleteCommand : RecordableCommand
{
    
    public int Index { get; set; }
    protected override void Perform()
    {
        AppInfo.Todos.Delete(Index);
        Console.WriteLine("Задача удалена.");
    }
}
