namespace TodoList;

internal enum TodoStatus { NotStarted, InProgress, Completed, Postponed, Failed }

internal sealed class TodoItem
{
    public string Text { get; set; }
    public TodoStatus Status { get; set; }
    public DateTime LastUpdate { get; set; }
    public TodoItem(string text, TodoStatus status = TodoStatus.NotStarted, DateTime? lastUpdate = null)
    {
        Text = text; Status = status; LastUpdate = lastUpdate ?? DateTime.Now;
    }
    public TodoItem Copy() => new(Text, Status, LastUpdate);
    public string GetFullInfo() => $"Статус: {Status}\nДата последнего изменения: {LastUpdate:dd.MM.yyyy HH:mm}\nТекст задачи:\n{Text}";
}
