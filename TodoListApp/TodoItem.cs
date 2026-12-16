public class TodoItem
{
    private const int PreviewLength = 30;

    public string Text { get; private set; }
    public TodoStatus Status { get; private set; } = TodoStatus.NotStarted;
    public DateTime LastUpdate { get; private set; }

    public string StatusText
    {
        get
        {
            switch (Status)
            {
                case TodoStatus.NotStarted: return "Не начата";
                case TodoStatus.InProgress: return "В процессе";
                case TodoStatus.Completed: return "Выполнена";
                case TodoStatus.Postponed: return "Отложена";
                case TodoStatus.Failed: return "Провалена";
                default: return "Неизвестно";
            }
        }
    }

    public TodoItem(string text)
    {
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string text)
    {
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public string Preview()
    {
        string line = Text.Replace('\n', ' ').Replace('\t', ' ');
        if (line.Length <= PreviewLength) return line;
        int length = PreviewLength;
        if (char.IsHighSurrogate(line[length - 1])) length--;
        return line[..length] + "...";
    }

    public string GetShortInfo()
    {
        return $"{Preview(),-35}{StatusText,-18}{LastUpdate:dd.MM.yyyy HH:mm:ss}";
    }

    public string GetFullInfo()
    {
        return $"{Text}\nСтатус: {StatusText}\nИзменена: {LastUpdate:dd.MM.yyyy HH:mm:ss}";
    }
}
