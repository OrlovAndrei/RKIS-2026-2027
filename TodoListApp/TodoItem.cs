namespace TodoListApp;

public sealed class TodoItem
{
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void UpdateText(string text, DateTime? lastUpdate = null)
    {
        Text = text;
        LastUpdate = lastUpdate ?? DateTime.Now;
    }

    public void SetStatus(TodoStatus status, DateTime? lastUpdate = null)
    {
        Status = status;
        LastUpdate = lastUpdate ?? DateTime.Now;
    }

    public string GetShortText()
    {
        string oneLine = Text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
        return oneLine.Length > 30 ? oneLine[..30] + "..." : oneLine;
    }

    public string GetShortInfo() => $"{GetShortText()} | {Status} | {LastUpdate:yyyy-MM-dd HH:mm:ss}";
    public string GetFullInfo() => $"{Text}\nСтатус: {Status}\nИзменена: {LastUpdate:yyyy-MM-dd HH:mm:ss}";
}
