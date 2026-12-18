class TodoItem
{
    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Текст задачи пуст.");
        Text = text;
        IsDone = false;
        LastUpdate = DateTime.Now;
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
        if (string.IsNullOrWhiteSpace(newText)) throw new ArgumentException("Текст задачи пуст.");
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string StatusText() => (IsDone ? "выполнена" : "не выполнена");

    public string ShortText()
    {
        const int MaxTextLength = 30;
        string text = Text.Replace("\r", "").Replace("\n", " ");
        return text.Length > MaxTextLength ? text[..MaxTextLength] + "..." : text;
    }

    public string GetShortInfo() => $"{ShortText()} | {StatusText()} | {LastUpdate:g}";
    public string GetFullInfo() => $"{Text}\n{StatusText()}\n{LastUpdate:g}";
}
