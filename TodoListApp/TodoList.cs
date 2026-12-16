public class TodoList
{
    private TodoItem[] items = new TodoItem[2];
    public int Count { get; private set; }

    public string? FilePath { get; set; }

    public void Save()
    {
        if (FilePath != null) FileManager.SaveTodos(this, FilePath);
    }

    public void Add(TodoItem item)
    {
        if (Count == items.Length) IncreaseArray();
        items[Count] = item;
        Count++;
        Save();
    }

    private void IncreaseArray()
    {
        Array.Resize(ref items, items.Length * 2);
    }

    public TodoItem? GetItem(int index)
    {
        if (index < 0 || index >= Count) return null;
        return items[index];
    }

    public void Delete(int index)
    {
        if (GetItem(index) == null) return;
        for (int i = index; i < Count - 1; i++)
            items[i] = items[i + 1];
        Count--;
        Array.Clear(items, Count, 1);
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
                if (showDate) row += item.LastUpdate.ToString("dd.MM.yyyy HH:mm");
            }
            Console.WriteLine(row.TrimEnd());
        }
    }
}
