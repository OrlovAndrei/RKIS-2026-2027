using System.Collections;

namespace TodoListApp.Models;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;

    public int Count => _items.Count;
    public TodoItem this[int index] => _items[index];

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
        OnTodoAdded?.Invoke(item);
    }

    public TodoItem Delete(int index)
    {
        TodoItem item = GetItem(index);
        _items.RemoveAt(index);
        OnTodoDeleted?.Invoke(item);
        return item;
    }

    public void Insert(int index, TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Insert(index, item);
        OnTodoAdded?.Invoke(item);
    }

    public void Update(int index, string newText)
    {
        TodoItem item = GetItem(index);
        item.UpdateText(newText);
        OnTodoUpdated?.Invoke(item);
    }

    public void SetStatus(int index, TodoStatus status)
    {
        TodoItem item = GetItem(index);
        item.SetStatus(status);
        OnStatusChanged?.Invoke(item);
    }

    public void Restore(int index, string text, TodoStatus status, DateTime lastUpdate)
    {
        TodoItem item = GetItem(index);
        item.Restore(text, status, lastUpdate);
        OnTodoUpdated?.Invoke(item);
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= _items.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Задача с таким индексом не найдена.");

        return _items[index];
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        var headers = new List<string>();
        if (showIndex) headers.Add("Индекс");
        headers.Add("Задача");
        if (showStatus) headers.Add("Статус");
        if (showDate) headers.Add("Дата изменения");

        var rows = new List<List<string>>();
        for (int i = 0; i < _items.Count; i++)
        {
            TodoItem item = _items[i];
            var row = new List<string>();
            if (showIndex) row.Add(i.ToString());

            string shortText = item.Text.Length > 30
                ? item.Text[..30] + "..."
                : item.Text;
            row.Add(shortText.Replace("\n", " "));

            if (showStatus) row.Add(item.Status.ToString());
            if (showDate) row.Add(item.LastUpdate.ToString("yyyy-MM-dd HH:mm"));
            rows.Add(row);
        }

        int[] widths = headers.Select((header, column) =>
            Math.Max(header.Length, rows.Max(row => row[column].Length))).ToArray();

        PrintRow(headers, widths);
        Console.WriteLine(string.Join("-+-", widths.Select(width => new string('-', width))));
        foreach (List<string> row in rows)
            PrintRow(row, widths);
    }

    private static void PrintRow(IReadOnlyList<string> values, IReadOnlyList<int> widths)
    {
        Console.WriteLine(string.Join(" | ",
            values.Select((value, index) => value.PadRight(widths[index]))));
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in _items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
