public class TodoItem
{
    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public string StatusText => IsDone ? "выполнена" : "не выполнена";

    public TodoItem(string text)
    {
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, bool done, DateTime updated) : this(text)
    {
        IsDone = done;
        LastUpdate = updated;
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

    public string ShortText
    {
        get
        {
            const int limit = 30;
            string line = Text.Replace('\n', ' ').Replace('\t', ' ');
            return line.Length > limit ? line[..limit] + "..." : line;
        }
    }

    public string GetShortInfo() => $"{ShortText} {StatusText} {LastUpdate}";
    public string GetFullInfo() => $"{Text}\n{StatusText}\n{LastUpdate:dd.MM.yyyy HH:mm:ss}";
}
