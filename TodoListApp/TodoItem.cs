internal sealed class TodoItem
{
    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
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

    public string GetShortInfo() => $"{TaskTable.Preview(Text)} — {StatusName}, {LastUpdate.ToString(TaskTable.DateFormat)}";

    public string GetFullInfo()
    {
        return $"{Text}{Environment.NewLine}Статус: {StatusName}{Environment.NewLine}Дата изменения: {LastUpdate.ToString(TaskTable.DateFormat)}";
    }

    public string StatusName => Status switch
    {
        TodoStatus.NotStarted => "не начата",
        TodoStatus.InProgress => "в процессе",
        TodoStatus.Completed => "выполнена",
        TodoStatus.Postponed => "отложена",
        TodoStatus.Failed => "провалена",
        _ => throw new InvalidOperationException("Неизвестный статус задачи.")
    };
}
