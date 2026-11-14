namespace TodoListApp;

internal sealed class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private TodoItem?[] _items = new TodoItem?[InitialCapacity];
    private int _count;
    private readonly string? _filePath;

    public TodoList(string? filePath = null) => _filePath = filePath;

    public int Count => _count;

    internal void Save()
    {
        if (_filePath is not null)
            FileManager.SaveTodos(this, _filePath);
    }

    public void Add(TodoItem item)
    {
        if (_count == _items.Length)
            _items = IncreaseArray(_items, item);
        else
            _items[_count] = item;

        _count++;
    }

    public bool Delete(int index)
    {
        if (GetItem(index) is null)
            return false;

        for (int next = index + 1; next < _count; next++)
            _items[next - 1] = _items[next];
        _items[--_count] = null;
        return true;
    }

    public TodoItem? GetItem(int index) => index >= 0 && index < _count ? _items[index] : null;

    public bool Done(int index)
    {
        if (GetItem(index) is not { } item)
            return false;

        item.MarkDone();
        return true;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (_count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        PrintRow("Индекс", "Задача", "Статус", "Изменено");
        for (int index = 0; index < _count; index++)
        {
            TodoItem item = _items[index]!;
            PrintRow(index.ToString(), item.GetPreviewText(), item.GetStatusText(), item.GetDateText());
        }

        void PrintRow(string index, string text, string status, string date)
        {
            string row = showIndex ? index.PadRight(10) + " | " : "";
            row += text.PadRight(TodoItem.PreviewLength + TodoItem.Truncation.Length);
            if (showDone)
                row += " | " + status.PadRight(14);
            if (showDate)
                row += " | " + date;
            Console.WriteLine(row.TrimEnd());
        }
    }

    private static TodoItem?[] IncreaseArray(TodoItem?[] items, TodoItem item)
    {
        var expanded = new TodoItem?[items.Length * GrowthFactor];
        Array.Copy(items, expanded, items.Length);
        expanded[items.Length] = item;
        return expanded;
    }
}
