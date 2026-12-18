public sealed class UpdateCommand : RecordableCommand
{
    
    public int Index { get; set; }
    public string Text { get; set; } = "";
    protected override void Perform()
    {
        AppInfo.Todos.GetItem(Index).UpdateText(Text);
        Console.WriteLine("Задача обновлена.");
    }
}
