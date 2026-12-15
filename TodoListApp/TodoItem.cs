class TodoItem(string text)
{
    public string Text { get; private set; } = text;
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; } = DateTime.Now;
    public string StatusText => Status.ToString();
    public string DateText => LastUpdate.ToString("dd.MM.yyyy HH:mm:ss");

    public string Preview
    {
        get
        {
            string line = Text.Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ');
            return line.Length > 30 ? line[..30] + "..." : line;
        }
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate) : this(text)
    {
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void SetStatus(TodoStatus status, DateTime? time = null)
    {
        Status = status;
        LastUpdate = time ?? DateTime.Now;
    }

    public void UpdateText(string newText, DateTime? time = null)
    {
        Text = newText;
        LastUpdate = time ?? DateTime.Now;
    }

    public string GetShortInfo() => $"{Preview,-35}{StatusText,-15}{DateText}";
    public string GetFullInfo() => $"{Text}\nСтатус: {StatusText}\nИзменено: {DateText}";
}
