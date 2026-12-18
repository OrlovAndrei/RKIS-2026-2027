class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private TodoItem[] items = new TodoItem[InitialCapacity];
    private int count;
    public int Count => count;

    public void Add(TodoItem item)
    {
        if (count == items.Length) IncreaseArray(items, item);
        else items[count++] = item;
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentException("Задача не найдена.");
        return items[index];
    }

    public void Delete(int index)
    {
        GetItem(index);
        for (int i = index; i < count - 1; i++) items[i] = items[i + 1];
        items[--count] = null!;
    }

    private void IncreaseArray(TodoItem[] current, TodoItem item)
    {
        var expanded = new TodoItem[current.Length * GrowthFactor];
        for (int i = 0; i < count; i++) expanded[i] = current[i];
        expanded[count++] = item;
        items = expanded;
    }



    public void Done(int index) => GetItem(index).MarkDone();

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = GetItem(i);
            var cells = new List<string>();
            if (showIndex) cells.Add(i.ToString());
            cells.Add(item.ShortText());
            if (showDone) cells.Add(item.StatusText());
            if (showDate) cells.Add(item.LastUpdate.ToString("g"));
            rows.Add(cells.ToArray());
        }
        if (rows.Count == 0) return;
        int[] widths = new int[rows[0].Length];
        foreach (string[] row in rows)
            for (int i = 0; i < row.Length; i++)
                widths[i] = Math.Max(widths[i], row[i].Length);
        foreach (string[] row in rows)
            Console.WriteLine(string.Join(" | ", row.Select((cell, i) => cell.PadRight(widths[i]))));
    }


}
