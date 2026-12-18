using System.Globalization;

namespace TodoList;

internal enum TodoStatus { NotStarted, InProgress, Completed, Postponed, Failed }

internal sealed class TodoItem
{
    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public TodoItem(string text, TodoStatus status = TodoStatus.NotStarted, DateTime? lastUpdate = null)
    {
        Text = text; Status = status; LastUpdate = lastUpdate ?? DateTime.Now;
    }
    public void UpdateText(string text) { Text = text; LastUpdate = DateTime.Now; }
    public void SetStatus(TodoStatus status) { Status = status; LastUpdate = DateTime.Now; }
    public string GetShortInfo()
    {
        string text = Text.Replace('\r', ' ').Replace('\n', ' ');
        int[] elements = StringInfo.ParseCombiningCharacters(text);
        return elements.Length > 30 ? text[..elements[30]] + "..." : text;
    }
    public TodoItem Copy() => new(Text, Status, LastUpdate);
    public string GetFullInfo() => $"Статус: {Status}\nДата последнего изменения: {LastUpdate:dd.MM.yyyy HH:mm}\nТекст задачи:\n{Text}";
}
