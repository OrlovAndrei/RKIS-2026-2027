namespace TodoListApp;

public class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private const int MaxPreviewLength = 30;

    private TodoItem[] _items;
    private int _count;

    public int Count => _count;

    public TodoList()
    {
        _items = new TodoItem[InitialCapacity];
        _count = 0;
    }

    public void Add(TodoItem item)
    {
        if (_count >= _items.Length)
        {
            _items = IncreaseArray(_items, item);
        }
        else
        {
            _items[_count] = item;
        }
        _count++;
    }

    public TodoItem? GetItem(int index)
    {
        if (index < 0 || index >= _count)
        {
            return null;
        }
        return _items[index];
    }

    public bool Delete(int index)
    {
        if (index < 0 || index >= _count)
        {
            return false;
        }

        for (int i = index; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _count--;
        _items[_count] = null!;
        return true;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (_count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        string header = "";
        if (showIndex) header += "ID".PadRight(6) + " | ";
        header += "Task".PadRight(MaxPreviewLength + 2);
        if (showDone) header += " | " + "Status".PadRight(14);
        if (showDate) header += " | " + "Updated".PadRight(18);

        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        for (int i = 0; i < _count; i++)
        {
            TodoItem item = _items[i];
            string singleLine = (item.Text ?? "").Replace("\n", " ").Replace("\r", "");
            string previewText = singleLine.Length > MaxPreviewLength
                ? singleLine.Substring(0, MaxPreviewLength - 3) + "..."
                : singleLine;

            string row = "";
            if (showIndex) row += (i + 1).ToString().PadRight(6) + " | ";
            row += previewText.PadRight(MaxPreviewLength + 2);

            if (showDone)
            {
                string statusText = item.IsDone ? "выполнена" : "не выполнена";
                row += " | " + statusText.PadRight(14);
            }

            if (showDate)
            {
                row += " | " + item.LastUpdate.ToString("dd.MM.yyyy HH:mm").PadRight(18);
            }

            Console.WriteLine(row);
        }
    }

    private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
    {
        int newSize = items.Length * GrowthFactor;
        Console.WriteLine($"[System] Array full ({items.Length} items). Resizing to {newSize}...");

        TodoItem[] newItems = new TodoItem[newSize];
        for (int i = 0; i < items.Length; i++)
        {
            newItems[i] = items[i];
        }
        newItems[items.Length] = item;
        return newItems;
    }
}
