internal sealed class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private TodoItem[] items = new TodoItem[InitialCapacity];

    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
            IncreaseArray(items, item);
        else
            items[Count] = item;
        Count++;
    }

    public void Delete(int index)
    {
        _ = GetItem(index);
        Array.Copy(items, index + 1, items, index, Count - index - 1);
        Array.Clear(items, --Count, 1);
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        TaskDisplay.Header(showIndex, showDone, showDate);
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = items[i];
            TaskDisplay.Row(i.ToString(), TaskDisplay.Shorten(item.Text), item.StatusLabel,
                TaskDisplay.Date(item.LastUpdate), showIndex, showDone, showDate);
        }
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс задачи вне списка.");
        return items[index];
    }

    private void IncreaseArray(TodoItem[] currentItems, TodoItem item)
    {
        var expanded = new TodoItem[currentItems.Length * GrowthFactor];
        Array.Copy(currentItems, expanded, Count);
        expanded[Count] = item;
        items = expanded;
    }
}
