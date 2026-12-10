internal sealed class TodoItem
{
    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now) { }

    internal TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = RequireText(text);
        Status = status;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public string StatusLabel => Status.ToString();

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = RequireText(newText);
        LastUpdate = DateTime.Now;
    }

    internal TodoItem Copy() => new(Text, Status, LastUpdate);

    public string GetShortInfo() => $"{TaskDisplay.Shorten(Text)} | {StatusLabel} | {TaskDisplay.Date(LastUpdate)}";

    public string GetFullInfo()
        => $"{Text}{Environment.NewLine}Статус: {StatusLabel}{Environment.NewLine}Обновлена: {TaskDisplay.Date(LastUpdate)}";

    private static string RequireText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст задачи пуст.", nameof(text));
        return text;
    }
}
