using System;

public class TodoItem
{
    private const int MaxPreviewLength = 30;
    private const string DateFormat = "dd.MM.yyyy HH:mm";
    private const string StatusDone = "сделано";
    private const string StatusNotDone = "не сделано";
    private const string Ellipsis = "...";

    private string text;
    private bool isDone;
    private DateTime lastUpdate;

    public string Text
    {
        get => text;
        private set => text = value;
    }

    public bool IsDone
    {
        get => isDone;
        private set => isDone = value;
    }

    public DateTime LastUpdate
    {
        get => lastUpdate;
        private set => lastUpdate = value;
    }

    public TodoItem(string text)
    {
        this.text = text;
        this.isDone = false;
        this.lastUpdate = DateTime.Now;
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        this.text = text;
        this.isDone = isDone;
        this.lastUpdate = lastUpdate;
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
        string preview = GetFormattedPreview();
        string status = IsDone ? StatusDone : StatusNotDone;
        string date = LastUpdate.ToString(DateFormat);
        return $"{preview} | {status} | {date}";
    }

    public string GetFormattedPreview()
    {
        string singleLine = (Text ?? string.Empty)
            .Replace("\r\n", " ")
            .Replace("\n", " ");

        if (singleLine.Length > MaxPreviewLength)
        {
            return singleLine.Substring(0, MaxPreviewLength) + Ellipsis;
        }

        return singleLine;
    }

    public string GetFullInfo()
    {
        string status = IsDone ? StatusDone : StatusNotDone;
        string date = LastUpdate.ToString(DateFormat);
        return $"{Text}\nСтатус: {status}\nПоследнее изменение: {date}";
    }
}