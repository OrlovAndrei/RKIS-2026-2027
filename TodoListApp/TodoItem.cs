namespace TodoListApp;

public class TodoItem
{
    private const int MaxPreviewLength = 30;

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text)
    {
        Text = text;
        IsDone = false;
        LastUpdate = DateTime.Now;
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
        string singleLine = (Text ?? "").Replace("\n", " ").Replace("\r", "");
        string shortText = singleLine.Length > MaxPreviewLength
            ? singleLine.Substring(0, MaxPreviewLength - 3) + "..."
            : singleLine;

        string status = IsDone ? "выполнена" : "не выполнена";
        return $"{shortText} | {status} | {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo()
    {
        string status = IsDone ? "выполнена" : "не выполнена";
        return $"Status: {status}\nLast updated: {LastUpdate:dd.MM.yyyy HH:mm}\nText:\n{Text}";
    }
}
