namespace TodoListApp;

public enum TodoStatus
{
    NotStarted,
    InProgress,
    Completed,
    Postponed,
    Failed
}

public sealed class TodoItem
{
    public string Text { get; private set; }

    public TodoStatus Status { get; private set; }

    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text)
        : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    internal TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void SetStatus(TodoStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        if (string.IsNullOrWhiteSpace(newText))
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(newText));

        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo()
    {
        string preview = GetTextPreview();
        return $"{preview} | {Status} | {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo()
    {
        return $"{Text}{Environment.NewLine}Статус: {Status}{Environment.NewLine}Дата последнего изменения: {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    internal string GetTextPreview()
    {
        string normalizedText = Text.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Replace('\n', ' ');

        return normalizedText.Length > 30 ? normalizedText[..30] + "..." : normalizedText;
    }
}
