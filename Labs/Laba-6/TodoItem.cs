public sealed class TodoItem
{
    private const int PreviewLength = 30;
    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text) : this(text, false, DateTime.Now) { }

    public TodoItem(string text, bool status, DateTime lastUpdate)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустая задача.");
        Text = text;
        IsDone = status;
        LastUpdate = lastUpdate;
    }

    public void UpdateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустая задача.");
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public void MarkDone() { IsDone = true; LastUpdate = DateTime.Now; }

    public string GetShortInfo()
    {
        string oneLine = Text.Replace('\n', ' ');
        string preview = oneLine.Length > PreviewLength ? oneLine[..PreviewLength] + "..." : oneLine;
        return $"{preview} | {(IsDone ? "выполнена" : "не выполнена")} | {LastUpdate:g}";
    }

    public string GetFullInfo() => $"{Text}\n{(IsDone ? "выполнена" : "не выполнена")}\n{LastUpdate:g}";

    public TodoItem Copy() => new(Text, IsDone, LastUpdate);
}
