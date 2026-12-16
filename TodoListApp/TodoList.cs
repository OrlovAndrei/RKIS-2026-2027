using System.Collections;

public class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items = new List<TodoItem>();

    public int Count => items.Count;
    public TodoItem this[int index] => items[index];

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public string? FilePath { get; set; }

    public void Save()
    {
        if (FilePath != null) FileManager.SaveTodos(this, FilePath);
    }

    public void Add(TodoItem item)
    {
        items.Add(item);
        Save();
    }

    public void Delete(int index)
    {
        items.RemoveAt(index);
        Save();
    }

    public void Update(int index, string text)
    {
        items[index].UpdateText(text);
        Save();
    }

    public void SetStatus(int index, TodoStatus status)
    {
        items[index].SetStatus(status);
        Save();
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список пуст");
            return;
        }
        string header = showIndex ? "№".PadRight(5) : "";
        header += "Задача".PadRight(35);
        if (showStatus) header += "Статус".PadRight(18);
        if (showDate) header += "Изменена";
        Console.WriteLine(header.TrimEnd());

        for (int i = 0; i < Count; i++)
        {
            TodoItem item = items[i];
            string row = showIndex ? (i + 1).ToString().PadRight(5) : "";
            if (showStatus && showDate)
                row += item.GetShortInfo();
            else
            {
                row += item.Preview().PadRight(35);
                if (showStatus) row += item.StatusText.PadRight(18);
                if (showDate) row += item.LastUpdate.ToString("dd.MM.yyyy HH:mm:ss");
            }
            Console.WriteLine(row.TrimEnd());
        }
    }
}
