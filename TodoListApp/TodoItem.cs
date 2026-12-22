namespace TodoListApp;

internal sealed class TodoItem
{
    public const int PreviewLength = 30;
    public const string Truncation = "...";
    private const string DateFormat = "dd.MM.yyyy HH:mm:ss";

    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    internal TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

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

    public string GetPreviewText()
    {
        string preview = Text.ReplaceLineEndings(" ");
        return preview.Length > PreviewLength ? preview[..PreviewLength] + Truncation : preview;
    }

    public string GetStatusText() => Status switch
    {
        TodoStatus.NotStarted => "не начата",
        TodoStatus.InProgress => "в процессе",
        TodoStatus.Completed => "выполнена",
        TodoStatus.Postponed => "отложена",
        TodoStatus.Failed => "провалена",
        _ => Status.ToString()
    };

    internal string GetDateText() => LastUpdate.ToString(DateFormat);

    public string GetShortInfo() => $"{GetPreviewText()}, {GetStatusText()}, {GetDateText()}";

    public string GetFullInfo() =>
        $"{Text}{Environment.NewLine}Статус: {GetStatusText()}{Environment.NewLine}Изменено: {GetDateText()}";
}
