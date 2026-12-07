using System;

public class TodoItem
{
    private const int MaxPreviewLength = 30;
    private const string DateFormat = "dd.MM.yyyy HH:mm";
    private const string Ellipsis = "...";

    private string text;
    private TodoStatus status;
    private DateTime lastUpdate;

    public string Text
    {
        get => text;
        private set => text = value;
    }

    public TodoStatus Status
    {
        get => status;
        private set => status = value;
    }

    public DateTime LastUpdate
    {
        get => lastUpdate;
        private set => lastUpdate = value;
    }

    public TodoItem(string text)
    {
        this.text = text;
        this.status = TodoStatus.NotStarted;
        this.lastUpdate = DateTime.Now;
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        this.text = text;
        this.status = status;
        this.lastUpdate = lastUpdate;
    }

    public void SetStatus(TodoStatus newStatus)
    {
        Status = newStatus;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetStatusText()
    {
        return Status switch
        {
            TodoStatus.NotStarted => "не начато",
            TodoStatus.InProgress => "в процессе",
            TodoStatus.Completed => "выполнено",
            TodoStatus.Postponed => "отложено",
            TodoStatus.Failed => "провалено",
            _ => Status.ToString()
        };
    }

    public string GetShortInfo()
    {
        string preview = GetFormattedPreview();
        string date = LastUpdate.ToString(DateFormat);
        return $"{preview} | {GetStatusText()} | {date}";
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
        string date = LastUpdate.ToString(DateFormat);
        return $"{Text}\nСтатус: {GetStatusText()}\nПоследнее изменение: {date}";
    }
}