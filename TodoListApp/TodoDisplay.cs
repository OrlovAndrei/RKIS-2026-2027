using System.Globalization;

internal static class TodoDisplay
{
    private const int PreviewLength = 30;
    private const int IndexWidth = 6;
    private const int TextWidth = 33;
    private const int StatusWidth = 13;
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    internal static string ShortText(string text)
    {
        string oneLine = text.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        int[] characterStarts = StringInfo.ParseCombiningCharacters(oneLine);
        return characterStarts.Length > PreviewLength
            ? oneLine[..characterStarts[PreviewLength]] + "..."
            : oneLine;
    }

    internal static string Status(bool done) => done ? "выполнена" : "не выполнена";

    internal static string Date(DateTime value) =>
        value.ToString(DateFormat, CultureInfo.InvariantCulture);

    internal static void WriteHeader(bool showIndex, bool showStatus, bool showDate) =>
        WriteRow("Индекс", "Текст задачи", "Статус", "Дата изменения", showIndex, showStatus, showDate);

    internal static void WriteRow(
        string index, string text, string status, string date,
        bool showIndex, bool showStatus, bool showDate)
    {
        if (showIndex)
        {
            Console.Write(index.PadRight(IndexWidth) + " | ");
        }

        Console.Write(showStatus || showDate ? text.PadRight(TextWidth) : text);

        if (showStatus)
        {
            Console.Write(" | " + (showDate ? status.PadRight(StatusWidth) : status));
        }

        if (showDate)
        {
            Console.Write(" | " + date);
        }

        Console.WriteLine();
    }
}
