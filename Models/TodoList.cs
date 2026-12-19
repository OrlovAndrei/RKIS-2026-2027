using System.Collections;
namespace TodoListApp.Models;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();
    public int Count => _items.Count;
    public TodoItem this[int index] => GetItem(index);
    public void Add(TodoItem item) => _items.Add(item ?? throw new ArgumentNullException(nameof(item)));

    public void Delete(int index)
    {
        ValidateIndex(index);
        _items.RemoveAt(index);
    }

    public TodoItem GetItem(int index)
    {
        ValidateIndex(index);
        return _items[index];
    }

    public void SetStatus(int index, TodoStatus status) => GetItem(index).SetStatus(status);
    public void Update(int index, string text) => GetItem(index).UpdateText(text);


    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (_items.Count == 0) { Console.WriteLine("Список задач пуст."); return; }
        var rows = _items.Select((item, index) => new List<string>
        {
            index.ToString(),
            item.Text.Length <= 30 ? item.Text : item.Text[..30] + "...",
            item.Status.ToString(),
            item.LastUpdate.ToString("yyyy-MM-dd HH:mm")
        }).ToList();
        var selected = new List<int>();
        if (showIndex) selected.Add(0);
        selected.Add(1);
        if (showStatus) selected.Add(2);
        if (showDate) selected.Add(3);
        string[] headers = { "№", "Задача", "Статус", "Изменено" };
        var widths = selected.Select(i => Math.Max(headers[i].Length, rows.Max(row => row[i].Length))).ToArray();
        Console.WriteLine(string.Join(" | ", selected.Select((column, i) => headers[column].PadRight(widths[i]))));
        Console.WriteLine(string.Join("-+-", widths.Select(width => new string('-', width))));
        foreach (var row in rows)
            Console.WriteLine(string.Join(" | ", selected.Select((column, i) => row[column].PadRight(widths[i]))));
    }

    public IEnumerable<TodoItem> Enumerate()
    {
        foreach (var item in _items) yield return item;
    }

    public TodoList Clone()
    {
        var copy = new TodoList();
        foreach (var item in _items) copy.Add(item.Clone());
        return copy;
    }

    public void ReplaceWith(TodoList source)
    {
        _items.Clear();
        foreach (var item in source) _items.Add(item.Clone());
    }

    public IEnumerator<TodoItem> GetEnumerator() => Enumerate().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= _items.Count) throw new ArgumentOutOfRangeException(nameof(index), "Задачи с таким индексом нет.");
    }
}