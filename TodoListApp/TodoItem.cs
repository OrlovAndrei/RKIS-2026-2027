public class TodoItem
{
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public string StatusText => Status switch
    {
        TodoStatus.NotStarted => "не начато",
        TodoStatus.InProgress => "в процессе",
        TodoStatus.Completed => "выполнено",
        TodoStatus.Postponed => "отложено",
        TodoStatus.Failed => "провалено",
        _ => "неизвестно"
    };

    public TodoItem(string text)
    {
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, TodoStatus status, DateTime updated) : this(text)
    {
        Status = status;
        LastUpdate = updated;
    }

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string ShortText
    {
        get
        {
            const int limit = 30;
            string line = Text.Replace('\n', ' ').Replace('\t', ' ');
            return line.Length > limit ? line[..limit] + "..." : line;
        }
    }

    public string GetShortInfo() => $"{ShortText} {StatusText} {LastUpdate}";
    public string GetFullInfo() => $"{Text}\n{StatusText}\n{LastUpdate:dd.MM.yyyy HH:mm:ss}";
}
