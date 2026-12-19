namespace TodoListApp.Models;

public sealed class TodoItem
{
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text, TodoStatus status = TodoStatus.NotStarted, DateTime? lastUpdate = null)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));

        Text = text;
        Status = status;
        LastUpdate = lastUpdate ?? DateTime.Now;
    }

    public void SetStatus(TodoStatus status)
    {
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

    public void Restore(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public string GetShortInfo()
    {
        const int maxTextLength = 30;
        string shortText = Text.Length > maxTextLength ? Text[..maxTextLength] + "..." : Text;
        return $"{shortText} | {Status} | {LastUpdate:yyyy-MM-dd HH:mm}";
    }

    public string GetFullInfo() =>
        $"Текст: {Text}{Environment.NewLine}Статус: {Status}{Environment.NewLine}Дата изменения: {LastUpdate:yyyy-MM-dd HH:mm:ss}";
}
