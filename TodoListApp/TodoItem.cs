using System;


public enum TodoStatus
{
    NotStarted,
    InProgress,
    Completed,
    Postponed,
    Failed
}

public class TodoItem
{
    public string Text { get; set; }
    public TodoStatus Status { get; set; }
    public DateTime LastUpdate { get; set; }

    public TodoItem(string text)
    {
        Text = text;
        Status = TodoStatus.NotStarted;
        LastUpdate = DateTime.Now;
    }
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

    public string GetShortInfo()
    {
        string oneLine = Text.Replace("\r", "").Replace("\n", " ").Trim();
        if (oneLine.Length > 30) oneLine = oneLine.Substring(0, 30) + "...";
        return $"{oneLine} | {Status} | {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo() => $"{Text}\nСтатус: {Status}\nДата изменения: {LastUpdate}";
}