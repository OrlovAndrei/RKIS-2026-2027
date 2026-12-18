internal sealed class TodoList
{
    private const int InitialCapacity = 2;
    private const int CapacityMultiplier = 2;
    private TodoItem?[] items = new TodoItem?[InitialCapacity];

    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
        {
            items = IncreaseArray(items, item);
        }
        else
        {
            items[Count] = item;
        }

        Count++;
    }

    public bool Delete(int index)
    {
        if (index < 0 || index >= Count)
        {
            return false;
        }

        for (int nextIndex = index + 1; nextIndex < Count; nextIndex++)
        {
            items[nextIndex - 1] = items[nextIndex];
        }

        Count--;
        items[Count] = null;
        return true;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        TodoDisplay.WriteHeader(showIndex, showDone, showDate);
        for (int index = 0; index < Count; index++)
        {
            if (items[index] is TodoItem item)
            {
                TodoDisplay.WriteRow(
                    (index + 1).ToString(),
                    TodoDisplay.ShortText(item.Text),
                    TodoDisplay.Status(item.IsDone),
                    TodoDisplay.Date(item.LastUpdate),
                    showIndex, showDone, showDate);
            }
        }
    }

    public TodoItem? GetItem(int index) =>
        index >= 0 && index < Count ? items[index] : null;

    private TodoItem?[] IncreaseArray(TodoItem?[] items, TodoItem item)
    {
        var expanded = new TodoItem?[items.Length * CapacityMultiplier];
        Array.Copy(items, expanded, items.Length);
        expanded[items.Length] = item;
        return expanded;
    }
}
