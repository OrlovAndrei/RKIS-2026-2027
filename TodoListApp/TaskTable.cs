internal static class TaskTable
{
    public const string DateFormat = "dd.MM.yyyy HH:mm:ss";
    private const int PreviewLength = 30;
    private const int TextWidth = 33;
    private const int IndexWidth = 6;
    private const int StatusWidth = 15;
    private const int DateWidth = 19;

    public static string Preview(string text)
    {
        string singleLine = text.ReplaceLineEndings(" ").Replace('\t', ' ');
        return singleLine.Length <= PreviewLength ? singleLine : singleLine[..PreviewLength] + "...";
    }

    public static void PrintRow(string text, string? index, string? status, string? date)
    {
        if (index is not null)
        {
            Console.Write(index.PadRight(IndexWidth) + "  ");
        }

        if (status is null && date is null)
        {
            Console.WriteLine(text);
            return;
        }

        Console.Write(text.PadRight(TextWidth));
        if (status is not null)
        {
            Console.Write("  " + status.PadRight(StatusWidth));
        }

        if (date is not null)
        {
            Console.Write("  " + date.PadRight(DateWidth));
        }

        Console.WriteLine();
    }
}
