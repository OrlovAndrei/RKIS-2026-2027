using System.Collections;

internal sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items = [];
    private string? storagePath;

    public int Count => items.Count;

    public TodoItem this[int index] => items[index];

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
        items.Add(item);
        Save();
    }

    public bool Delete(int index)
    {
        if (GetItem(index) is null)
        {
            return false;
        }

        items.RemoveAt(index);
        Save();
        return true;
    }

    public bool SetStatus(int index, TodoStatus status)
    {
        TodoItem? item = GetItem(index);
        if (item is null)
        {
            return false;
        }

        item.SetStatus(status);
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

    public TodoItem? GetItem(int index) => index >= 0 && index < Count ? this[index] : null;

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        TaskTable.PrintRow("Задача", showIndex ? "Индекс" : null, showStatus ? "Статус" : null, showDate ? "Дата изменения" : null);
        int index = 0;
        foreach (TodoItem item in this)
        {
            TaskTable.PrintRow(
                TaskTable.Preview(item.Text),
                showIndex ? index.ToString() : null,
                showStatus ? item.StatusName : null,
                showDate ? item.LastUpdate.ToString(TaskTable.DateFormat) : null);
            index++;
        }
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items)
        {
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void Save()
    {
        if (storagePath is not null)
        {
            FileManager.SaveTodos(this, storagePath);
        }
    }
}
