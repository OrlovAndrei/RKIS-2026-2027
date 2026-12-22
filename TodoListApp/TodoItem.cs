using System.Globalization;

namespace TodoListApp;

internal class TodoItem
{
    private const string DateFormat = "dd.MM.yyyy HH:mm:ss";
    private const int PreviewLength = 30;
    private const string Ellipsis = "...";

    internal static int PreviewWidth => PreviewLength + Ellipsis.Length;

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public string StatusText => IsDone ? "сделано" : "не сделано";
    public string DateText => LastUpdate.ToString(DateFormat);

    public TodoItem(string text) : this(text, false, DateTime.Now)
    {
    }

    internal TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        Text = text;
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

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

    public string GetShortInfo()
    {
        return $"{GetPreview()} {StatusText} {DateText}";
    }

    public string GetFullInfo()
    {
        return $"{Text}\nСтатус: {StatusText}\nИзменена: {DateText}";
    }

    public string GetPreview()
    {
        string singleLine = Text.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        int[] positions = StringInfo.ParseCombiningCharacters(singleLine);
        return positions.Length > PreviewLength
            ? singleLine[..positions[PreviewLength]] + Ellipsis
            : singleLine;
    }
}
