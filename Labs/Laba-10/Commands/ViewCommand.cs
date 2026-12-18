public sealed class ViewCommand : RecordableCommand
{
    
    public bool ShowIndex { get; set; }
    public bool ShowStatus { get; set; }
    public bool ShowDate { get; set; }
    protected override void Perform()
    {
        AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
    }
}
