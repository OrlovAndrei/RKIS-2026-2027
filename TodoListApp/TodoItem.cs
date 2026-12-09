internal sealed class TodoItem
{
    public TodoItem(string text) : this(text, false, DateTime.Now) { }

    internal TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        Text = RequireText(text);
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public string StatusLabel => IsDone ? "выполнена" : "не выполнена";

    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = RequireText(newText);
        LastUpdate = DateTime.Now;
    }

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
