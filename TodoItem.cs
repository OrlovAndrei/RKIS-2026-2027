using System;
using System.Globalization;

namespace TodoListApp;

public sealed class TodoItem
{
    private const int PreviewLength = 30;
    private const string Ellipsis = "...";
    private const string DateFormat = "dd.MM.yyyy HH:mm:ss";
    internal const int TextWidth = PreviewLength + 3;
    internal const int StatusWidth = 12;

    public string Text { get; private set; }
    public bool IsDone { get; set; }
    public DateTime LastUpdate { get; private set; }
    internal string Status => IsDone ? "выполнена" : "не выполнена";
    internal string DisplayDate => LastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);

    public TodoItem(string text)
    {
        Text = ValidateText(text);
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
        Text = ValidateText(newText);
        LastUpdate = DateTime.Now;
    }

    private static string ValidateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));
        return text;
    }

    internal string GetPreview()
    {
        string line = Text.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ');
        // Не разрываем составной символ на границе первых 30 знаков.
        var characters = StringInfo.GetTextElementEnumerator(line);
        for (int i = 0; i < PreviewLength; i++)
            if (!characters.MoveNext())
                return line;

        return characters.MoveNext() ? line.Substring(0, characters.ElementIndex) + Ellipsis : line;
    }

    public string GetShortInfo() =>
        $"{GetPreview().PadRight(TextWidth)} | {Status.PadRight(StatusWidth)} | {DisplayDate}";

    public string GetFullInfo() =>
        $"{Text}\nСтатус: {Status}\nПоследнее изменение: {DisplayDate}";
}
