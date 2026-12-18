public sealed class TodoItem
{
    private const int PreviewLength = 30;
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now) { }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустая задача.");
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void UpdateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустая задача.");
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public void SetStatus(TodoStatus status) { Status = status; LastUpdate = DateTime.Now; }

    public string GetShortInfo()
    {
        string oneLine = Text.Replace('\n', ' ');
        string preview = oneLine.Length > PreviewLength ? oneLine[..PreviewLength] + "..." : oneLine;
        return $"{preview} | {Status.ToString()} | {LastUpdate:g}";
    }

    public string GetFullInfo() => $"{Text}\n{Status.ToString()}\n{LastUpdate:g}";

    public TodoItem Copy() => new(Text, Status, LastUpdate);
}
