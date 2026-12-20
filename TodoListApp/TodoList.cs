using System.Collections;

namespace TodoListApp;

internal sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();
    private readonly string _filePath;

    public TodoList(string filePath) => _filePath = filePath;

    public int Count => _items.Count;

    public TodoItem this[int index] => _items[index];

    internal void Save() => FileManager.SaveTodos(this, _filePath);

    public void Add(TodoItem item) => _items.Add(item);

    public bool Delete(int index)
    {
        if (GetItem(index) is null)
            return false;

        _items.RemoveAt(index);
        return true;
    }

    public TodoItem? GetItem(int index) => index >= 0 && index < Count ? this[index] : null;

    public bool SetStatus(int index, TodoStatus status)
    {
        if (GetItem(index) is not { } item)
            return false;

        item.SetStatus(status);
        return true;
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        PrintRow("Индекс", "Задача", "Статус", "Изменено");
        int index = 0;
        foreach (TodoItem item in this)
        {
            PrintRow(index.ToString(), item.GetPreviewText(), item.GetStatusText(), item.GetDateText());
            index++;
        }

        void PrintRow(string index, string text, string status, string date)
        {
            string row = showIndex ? index.PadRight(10) + " | " : "";
            row += text.PadRight(TodoItem.PreviewLength + TodoItem.Truncation.Length);
            if (showStatus)
                row += " | " + status.PadRight(14);
            if (showDate)
                row += " | " + date;
            Console.WriteLine(row.TrimEnd());
        }
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in _items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
