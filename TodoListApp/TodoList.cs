public class TodoList
{
    private TodoItem[] items = new TodoItem[2];
    public int Count { get; private set; }

    public TodoItem GetItem(int index) => items[index];

    public void Add(TodoItem item)
    {
        if (Count == items.Length) IncreaseArray(items, item);
        else items[Count] = item;
        Count++;
    }

    private void IncreaseArray(TodoItem[] items, TodoItem item)
    {
        Array.Resize(ref items, items.Length * 2);
        items[Count] = item;
        this.items = items;
    }

    public void Delete(int index)
    {
        for (int i = index; i < Count - 1; i++) items[i] = items[i + 1];
        Array.Clear(items, --Count, 1);
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        void Row(string index, string text, string status, string date)
        {
            if (showIndex) Console.Write($"{index,-7}");
            Console.Write($"{text,-35}");
            if (showDone) Console.Write($"{status,-15}");
            if (showDate) Console.Write(date);
            Console.WriteLine();
        }

        Row("Индекс", "Задача", "Статус", "Изменено");
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = items[i];
            Row(i.ToString(), item.ShortText, item.StatusText, item.LastUpdate.ToString("dd.MM.yyyy HH:mm:ss"));
        }
    }
}
