namespace TodoListApp;

public sealed class TodoList
{
    private readonly List<TodoItem> _items;
    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;
    public TodoList() : this(Array.Empty<TodoItem>()) { }
    public TodoList(IEnumerable<TodoItem> items) => _items = items?.Where(item => item is not null).ToList() ?? new();
    public int Count => _items.Count;
    public TodoItem? this[int index] => GetItem(index);
    public void Add(TodoItem item) { ArgumentNullException.ThrowIfNull(item); _items.Add(item); OnTodoAdded?.Invoke(item); }
    public bool Delete(int index) { var item = GetItem(index); if (item is null) return false; _items.RemoveAt(index); OnTodoDeleted?.Invoke(item); return true; }
    public TodoItem? GetItem(int index) => index >= 0 && index < _items.Count ? _items[index] : null;
    public bool Update(int index, string text) { var item = GetItem(index); if (item is null) return false; item.UpdateText(text); OnTodoUpdated?.Invoke(item); return true; }
    public bool SetStatus(int index, TodoStatus status) { var item = GetItem(index); if (item is null) return false; item.SetStatus(status); OnStatusChanged?.Invoke(item); return true; }
    public IEnumerable<TodoItem> Enumerate() { foreach (var item in _items) yield return item; }
    public string View(bool showIndex, bool showStatus, bool showDate)
    {
        if (_items.Count == 0) return "Список задач пуст.";
        var rows = _items.Select((item, index) => new[] { index.ToString(), item.Text.Length > 30 ? item.Text[..30] + "..." : item.Text, item.Status.ToString(), item.LastUpdate.ToString("g") }).ToList();
        var selected = new List<int>(); if (showIndex) selected.Add(0); selected.Add(1); if (showStatus) selected.Add(2); if (showDate) selected.Add(3);
        var headers = new[] { "#", "Задача", "Статус", "Изменено" };
        var widths = selected.Select(column => Math.Max(headers[column].Length, rows.Max(row => row[column].Length))).ToArray();
        var lines = new List<string> { string.Join(" | ", selected.Select((column, i) => headers[column].PadRight(widths[i]))), string.Join("-+-", widths.Select(width => new string('-', width))) };
        lines.AddRange(rows.Select(row => string.Join(" | ", selected.Select((column, i) => row[column].PadRight(widths[i])))));
        return string.Join(Environment.NewLine, lines);
    }
    public IReadOnlyList<TodoItem> Snapshot() => _items.ToArray();
}
