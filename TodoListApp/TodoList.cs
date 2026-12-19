class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items = new();
    internal List<TodoItem> Items => items;
    public int Count => items.Count;
    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;
    public event Action? OnRestored;

    public void Add(TodoItem item)
    {
        items.Add(item);
        OnTodoAdded?.Invoke(item);
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentException("Задача не найдена.");
        return items[index];
    }

    public void Delete(int index)
    {
        TodoItem item = GetItem(index);
        items.RemoveAt(index);
        OnTodoDeleted?.Invoke(item);
    }



    public TodoItem this[int index] => GetItem(index);

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items) yield return item;
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    public void SetStatus(int index, TodoStatus status)
    {
        TodoItem item = GetItem(index);
        item.SetStatus(status);
        OnStatusChanged?.Invoke(item);
    }

    public void Update(int index, string text)
    {
        TodoItem item = GetItem(index);
        item.UpdateText(text);
        OnTodoUpdated?.Invoke(item);
    }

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

    public TodoList Copy()
    {
        var copy = new TodoList();
        foreach (TodoItem item in items)
            copy.Add(new TodoItem(item.Text, item.Status, item.LastUpdate));
        return copy;
    }

    public void CopyFrom(TodoList source)
    {
        TodoList copy = source.Copy();
        items.Clear();
        foreach (TodoItem item in copy) items.Add(item);
        OnRestored?.Invoke();
    }
}
