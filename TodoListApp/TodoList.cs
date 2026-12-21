using System.Collections;
using System.Text;

namespace TodoListApp;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();

    public int Count => _items.Count;

    public TodoItem this[int index] => _items[index];

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public TodoItem GetItem(int index) => this[index];

    public void Delete(int index)
    {
        _items.RemoveAt(index);
    }

    public void SetStatus(int index, TodoStatus status)
    {
        this[index].SetStatus(status);
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        List<string> headers = new();
        if (showIndex)
            headers.Add("Индекс");
        headers.Add("Текст задачи");
        if (showStatus)
            headers.Add("Статус");
        if (showDate)
            headers.Add("Дата изменения");

        List<string[]> rows = new();
        for (int i = 0; i < _items.Count; i++)
        {
            TodoItem item = _items[i];
            List<string> row = new();
            if (showIndex)
                row.Add(i.ToString());
            row.Add(GetTextPreview(item.Text));
            if (showStatus)
                row.Add(item.Status.ToString());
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

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in _items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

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
