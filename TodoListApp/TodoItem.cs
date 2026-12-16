public class TodoItem
{
    private const int PreviewLength = 30;

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }
    public string StatusText => IsDone ? "Выполнена" : "Не выполнена";

    public TodoItem(string text)
    {
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate)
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

    public void UpdateText(string text)
    {
        Text = text;
        LastUpdate = DateTime.Now;
    }

    public string Preview()
    {
        string line = Text.Replace('\n', ' ').Replace('\t', ' ');
        if (line.Length <= PreviewLength) return line;
        return line[..PreviewLength] + "...";
    }

    public string GetShortInfo()
    {
        return $"{Preview(),-35}{StatusText,-18}{LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo()
    {
        return $"{Text}\nСтатус: {StatusText}\nИзменена: {LastUpdate:dd.MM.yyyy HH:mm}";
    }
}
