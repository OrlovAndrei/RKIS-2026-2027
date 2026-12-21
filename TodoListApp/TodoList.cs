using System.Text;

namespace TodoListApp;

public sealed class TodoList
{
    private TodoItem?[] _items = new TodoItem?[2];

    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Count == _items.Length)
            IncreaseArray();

        _items[Count] = item;
        Count++;
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return _items[index]!;
    }

    public void Delete(int index)
    {
        GetItem(index);
        for (int i = index; i < Count - 1; i++)
            _items[i] = _items[i + 1];

        Count--;
        _items[Count] = null;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        List<string> headers = new();
        if (showIndex)
            headers.Add("Индекс");
        headers.Add("Текст задачи");
        if (showDone)
            headers.Add("Статус");
        if (showDate)
            headers.Add("Дата изменения");

        List<string[]> rows = new();
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = GetItem(i);
            List<string> row = new();
            if (showIndex)
                row.Add(i.ToString());
            row.Add(GetTextPreview(item.Text));
            if (showDone)
                row.Add(item.IsDone ? "сделано" : "не сделано");
            if (showDate)
                row.Add(item.LastUpdate.ToString("dd.MM.yyyy HH:mm"));
            rows.Add(row.ToArray());
        }

        int[] widths = new int[headers.Count];
        for (int i = 0; i < headers.Count; i++)
            widths[i] = headers[i].Length;

        foreach (string[] row in rows)
        {
            for (int i = 0; i < row.Length; i++)
                widths[i] = Math.Max(widths[i], row[i].Length);
        }

        Console.WriteLine(BuildTableBorder(widths));
        Console.WriteLine(BuildTableRow(headers, widths));
        Console.WriteLine(BuildTableBorder(widths));
        foreach (string[] row in rows)
            Console.WriteLine(BuildTableRow(row, widths));
        Console.WriteLine(BuildTableBorder(widths));
    }

    private void IncreaseArray()
    {
        int newLength = Math.Max(1, _items.Length * 2);
        TodoItem?[] largerItems = new TodoItem?[newLength];
        for (int i = 0; i < Count; i++)
            largerItems[i] = _items[i];

        _items = largerItems;
    }

    private static string GetTextPreview(string text)
    {
        const int previewLength = 30;
        string singleLineText = text.Replace('\r', ' ').Replace('\n', ' ');
        return singleLineText.Length <= previewLength
            ? singleLineText
            : singleLineText[..previewLength] + "...";
    }

    private static string BuildTableBorder(int[] widths)
    {
        StringBuilder border = new();
        foreach (int width in widths)
            border.Append('+').Append('-', width + 2);

        return border.Append('+').ToString();
    }

    private static string BuildTableRow(IReadOnlyList<string> cells, int[] widths)
    {
        StringBuilder row = new();
        for (int i = 0; i < cells.Count; i++)
            row.Append("| ").Append(cells[i].PadRight(widths[i])).Append(' ');

        return row.Append('|').ToString();
    }
}
