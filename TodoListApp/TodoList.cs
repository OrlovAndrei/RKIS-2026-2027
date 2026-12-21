internal sealed class TodoList
{
    private const int InitialCapacity = 2;
    private TodoItem?[] items = new TodoItem?[InitialCapacity];

    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
        {
            IncreaseArray();
        }

        items[Count] = item;
        Count++;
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
}
