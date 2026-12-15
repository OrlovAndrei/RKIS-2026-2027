class TodoItem(string text)
{
    public string Text { get; private set; } = text;
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; } = DateTime.Now;
    public string StatusText => IsDone ? "Сделано" : "Не сделано";
    public string DateText => LastUpdate.ToString("dd.MM.yyyy HH:mm:ss");

    public string Preview
    {
        get
        {
            string line = Text.Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ');
            return line.Length > 30 ? line[..30] + "..." : line;
        }
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate) : this(text)
    {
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

    public string GetShortInfo() => $"{Preview,-35}{StatusText,-15}{DateText}";
    public string GetFullInfo() => $"{Text}\nСтатус: {StatusText}\nИзменено: {DateText}";
}
