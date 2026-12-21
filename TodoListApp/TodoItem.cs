namespace TodoListApp;

public sealed class TodoItem
{
    public TodoItem(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate)
        : this(text)
    {
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }

    public bool IsDone { get; private set; }

    public DateTime LastUpdate { get; private set; }

    public void MarkDone()
    {
        IsDone = true;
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
        string status = IsDone ? "сделано" : "не сделано";
        return $"{GetTextPreview()} | {status} | {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo()
    {
        string status = IsDone ? "сделано" : "не сделано";
        return $"Текст: {Text}{Environment.NewLine}Статус: {status}{Environment.NewLine}Дата изменения: {LastUpdate:dd.MM.yyyy HH:mm}";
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
