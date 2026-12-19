namespace TodoListApp.Models;

public sealed class TodoItem
{
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text, TodoStatus status = TodoStatus.NotStarted, DateTime? lastUpdate = null)
    {
        Text = string.IsNullOrWhiteSpace(text) ? throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text)) : text;
        Status = status;
        LastUpdate = lastUpdate ?? DateTime.Now;
    }

    public void MarkDone() => SetStatus(TodoStatus.Completed);

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        if (string.IsNullOrWhiteSpace(newText)) throw new ArgumentException("Текст задачи не может быть пустым.", nameof(newText));
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo()
    {
        var shortText = Text.Length <= 30 ? Text : Text[..30] + "...";
        return $"{shortText} | {Status} | {LastUpdate:yyyy-MM-dd HH:mm}";
    }

    public string GetFullInfo() => $"Текст: {Text}{Environment.NewLine}Статус: {Status}{Environment.NewLine}Изменено: {LastUpdate:yyyy-MM-dd HH:mm:ss}";
    public TodoItem Clone() => new(Text, Status, LastUpdate);
}