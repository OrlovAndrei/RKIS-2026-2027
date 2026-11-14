namespace TodoListApp;

internal sealed class TodoItem
{
    public const int PreviewLength = 30;
    public const string Truncation = "...";
    private const string DateFormat = "dd.MM.yyyy HH:mm:ss";

    public TodoItem(string text) : this(text, false, DateTime.Now)
    {
    }

    internal TodoItem(string text, bool isDone, DateTime lastUpdate)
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

    public string GetPreviewText()
    {
        string preview = Text.ReplaceLineEndings(" ");
        return preview.Length > PreviewLength ? preview[..PreviewLength] + Truncation : preview;
    }

    public string GetStatusText() => IsDone ? "выполнена" : "не выполнена";

    internal string GetDateText() => LastUpdate.ToString(DateFormat);

    public string GetShortInfo() => $"{GetPreviewText()}, {GetStatusText()}, {GetDateText()}";

    public string GetFullInfo() =>
        $"{Text}{Environment.NewLine}Статус: {GetStatusText()}{Environment.NewLine}Изменено: {GetDateText()}";
}
