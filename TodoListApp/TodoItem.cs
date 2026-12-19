class TodoItem
{
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Текст задачи пуст.");
        Text = text;
        Status = TodoStatus.NotStarted;
        LastUpdate = DateTime.Now;
    }

    internal TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void SetStatus(TodoStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentException("Некорректный статус.");
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        if (string.IsNullOrWhiteSpace(newText)) throw new ArgumentException("Текст задачи пуст.");
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string StatusText() => Status.ToString();

    public string ShortText()
    {
        const int MaxTextLength = 30;
        string text = Text.Replace("\r", "").Replace("\n", " ");
        return text.Length > MaxTextLength ? text[..MaxTextLength] + "..." : text;
    }

    public string GetShortInfo() => $"{ShortText()} | {StatusText()} | {LastUpdate:g}";
    public string GetFullInfo() => $"{Text}\n{StatusText()}\n{LastUpdate:g}";
}
