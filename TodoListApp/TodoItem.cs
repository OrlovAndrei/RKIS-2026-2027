internal sealed class TodoItem
{
    public TodoItem(string text) : this(text, false, DateTime.Now)
    {
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        Text = text;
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
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo() => $"{TaskTable.Preview(Text)} — {StatusText()}, {LastUpdate.ToString(TaskTable.DateFormat)}";

    public string GetFullInfo()
    {
        return $"{Text}{Environment.NewLine}Статус: {StatusText()}{Environment.NewLine}Дата изменения: {LastUpdate.ToString(TaskTable.DateFormat)}";
    }

    private string StatusText() => IsDone ? "выполнена" : "не выполнена";
}
