using System;

namespace TodoListApp;

/// <summary>
/// Одна задача списка дел.
/// </summary>
public class TodoItem
{
    private const int ShortTextLength = 30;
    private const string Ellipsis = "...";
    private const string DateFormat = "dd.MM.yyyy HH:mm";

    private string _text;

    public TodoItem(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));
        }

        _text = text.Trim();
        Status = TodoStatus.NotStarted;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        : this(text)
    {
        Status = status;
        LastUpdate = lastUpdate;
    }

    public string Text => _text;

    public TodoStatus Status { get; private set; }

    public DateTime LastUpdate { get; private set; }

    public string StatusText => GetStatusText(Status);

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        if (string.IsNullOrWhiteSpace(newText))
        {
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(newText));
        }

        _text = newText.Trim();
        LastUpdate = DateTime.Now;
    }

    public void RestoreState(string text, TodoStatus status, DateTime lastUpdate)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            _text = text.Trim();
        }

        Status = status;
        LastUpdate = lastUpdate;
    }

    public string GetShortInfo()
    {
        return $"{ShortenText(_text)} {StatusText} {LastUpdate.ToString(DateFormat)}";
    }

    public string GetFullInfo()
    {
        return $"Задача: {_text}{Environment.NewLine}" +
               $"Статус: {StatusText}{Environment.NewLine}" +
               $"Последнее изменение: {LastUpdate.ToString(DateFormat)}";
    }

    public static string GetStatusText(TodoStatus status)
    {
        return status switch
        {
            TodoStatus.NotStarted => "не начато",
            TodoStatus.InProgress => "в процессе",
            TodoStatus.Completed => "выполнено",
            TodoStatus.Postponed => "отложено",
            TodoStatus.Failed => "провалено",
            _ => status.ToString()
        };
    }

    private static string ShortenText(string text)
    {
        string singleLine = text.Replace('\r', ' ').Replace('\n', ' ');

        if (singleLine.Length <= ShortTextLength)
        {
            return singleLine;
        }

        return singleLine[..ShortTextLength] + Ellipsis;
    }
}