internal sealed class TodoList
{
    private const int InitialCapacity = 2;
    private TodoItem?[] items = new TodoItem?[InitialCapacity];
    private string? storagePath;

    public int Count { get; private set; }

    public void ConnectStorage(string filePath)
    {
        storagePath = filePath;
        if (!File.Exists(filePath))
        {
            Save();
        }
    }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
        {
            IncreaseArray();
        }

        items[Count] = item;
        Count++;
        Save();
    }

    public bool Delete(int index)
    {
        if (GetItem(index) is null)
        {
            return false;
        }

        Array.Copy(items, index + 1, items, index, Count - index - 1);
        Count--;
        items[Count] = null;
        Save();
        return true;
    }

    public bool MarkDone(int index)
    {
        TodoItem? item = GetItem(index);
        if (item is null)
        {
            return false;
        }

        item.MarkDone();
        Save();
        return true;
    }

    public bool Update(int index, string text)
    {
        TodoItem? item = GetItem(index);
        if (item is null)
        {
            return false;
        }

        item.UpdateText(text);
        Save();
        return true;
    }

    public TodoItem? GetItem(int index) => index >= 0 && index < Count ? items[index] : null;

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        TaskTable.PrintRow("Задача", showIndex ? "Индекс" : null, showDone ? "Статус" : null, showDate ? "Дата изменения" : null);
        for (int index = 0; index < Count; index++)
        {
            TodoItem item = items[index]!;
            TaskTable.PrintRow(
                TaskTable.Preview(item.Text),
                showIndex ? index.ToString() : null,
                showDone ? (item.IsDone ? "выполнена" : "не выполнена") : null,
                showDate ? item.LastUpdate.ToString(TaskTable.DateFormat) : null);
        }
    }

    private void IncreaseArray() => Array.Resize(ref items, items.Length * 2);

    private void Save()
    {
        if (storagePath is not null)
        {
            FileManager.SaveTodos(this, storagePath);
        }
    }
}
