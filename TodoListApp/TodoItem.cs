using System.Globalization;

namespace TodoListApp;

public sealed class TodoItem
{
    private string _text = string.Empty;
    private TodoStatus _status;
    private DateTime _lastUpdate;

    public string Text { get => _text; private set => _text = value ?? string.Empty; }
    public TodoStatus Status { get => _status; private set => _status = value; }
    public bool IsDone => Status == TodoStatus.Completed;
    public DateTime LastUpdate { get => _lastUpdate; private set => _lastUpdate = value; }

    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now) { }
    public TodoItem(string text, bool isDone, DateTime lastUpdate) : this(text, isDone ? TodoStatus.Completed : TodoStatus.NotStarted, lastUpdate) { }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void MarkDone() => SetStatus(TodoStatus.Completed);

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        if (newText is null) throw new ArgumentNullException(nameof(newText));
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo()
    {
        var preview = Text.Length > 30 ? Text[..30] + "..." : Text;
        return $"{preview} | {Status} | {LastUpdate.ToString("g", CultureInfo.CurrentCulture)}";
    }

    public string GetFullInfo() =>
        $"Текст: {Text}{Environment.NewLine}Статус: {Status}{Environment.NewLine}Изменено: {LastUpdate.ToString("g", CultureInfo.CurrentCulture)}";

    internal void Restore(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }
}
