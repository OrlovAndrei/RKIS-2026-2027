internal sealed class TodoItem
{
    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text) : this(text, false, DateTime.Now)
    {
    }

    internal TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        Text = text;
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo() =>
        $"{TodoDisplay.ShortText(Text)} | {TodoDisplay.Status(IsDone)} | {TodoDisplay.Date(LastUpdate)}";

    public string GetFullInfo() =>
        $"{Text}{Environment.NewLine}Статус: {TodoDisplay.Status(IsDone)}{Environment.NewLine}" +
        $"Дата последнего изменения: {TodoDisplay.Date(LastUpdate)}";
}
