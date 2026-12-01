using System;

namespace TodoListApp;

/// <summary>
/// Одна задача списка дел.
/// </summary>
public class TodoItem
{
    private const int ShortTextLength = 30;
    private const string Ellipsis = "...";
    private const string DoneLabel = "сделано";
    private const string NotDoneLabel = "не сделано";
    private const string DateFormat = "dd.MM.yyyy HH:mm";

    private string _text;

    public TodoItem(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));
        }

        _text = text.Trim();
        IsDone = false;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate)
        : this(text)
    {
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public string Text => _text;

    public bool IsDone { get; private set; }

    public DateTime LastUpdate { get; private set; }

    public string StatusText => IsDone ? DoneLabel : NotDoneLabel;

    public void MarkDone()
    {
        IsDone = true;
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