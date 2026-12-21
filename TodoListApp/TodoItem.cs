namespace TodoListApp;

public sealed class TodoItem
{
    public TodoItem(string text)
        : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }

    public TodoStatus Status { get; private set; }

    public DateTime LastUpdate { get; private set; }

    public void SetStatus(TodoStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newText);
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo()
    {
        return $"{GetTextPreview()} | {Status} | {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo()
    {
        return $"Текст: {Text}{Environment.NewLine}Статус: {Status}{Environment.NewLine}Дата изменения: {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    private string GetTextPreview()
    {
        const int previewLength = 30;
        string singleLineText = Text.Replace('\r', ' ').Replace('\n', ' ');
        return singleLineText.Length <= previewLength
            ? singleLineText
            : singleLineText[..previewLength] + "...";
    }
}
