internal static class TaskDisplay
{
    private const int TextLimit = 30;
    private const int TextWidth = 34;
    private const int IndexWidth = 8;
    private const int StatusWidth = 16;

    public static string Date(DateTime value) => value.ToString("dd.MM.yyyy HH:mm:ss");

    public static string Shorten(string text)
    {
        string line = text.Replace("\r\n", " ↵ ").Replace("\n", " ↵ ").Replace("\r", " ↵ ").Replace('\t', ' ');
        // Unicode text elements keep combined characters and emoji intact.
        var elements = System.Globalization.StringInfo.ParseCombiningCharacters(line);
        return elements.Length > TextLimit ? line[..elements[TextLimit]] + "...." : line;
    }

    public static void Header(bool index, bool status, bool date)
        => Row("Индекс", "Задача", "Статус", "Обновлена", index, status, date);

    public static void Row(string index, string text, string status, string date,
                           bool showIndex, bool showStatus, bool showDate)
    {
        var columns = new List<string>();
        if (showIndex)
            columns.Add(index.PadRight(IndexWidth));
        columns.Add(text.PadRight(TextWidth));
        if (showStatus)
            columns.Add(status.PadRight(StatusWidth));
        if (showDate)
            columns.Add(date);

        Console.WriteLine(string.Join(" | ", columns).TrimEnd());
    }
}
