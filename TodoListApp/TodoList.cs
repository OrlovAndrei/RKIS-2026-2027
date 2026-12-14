class TodoList
{
    private TodoItem[] items = new TodoItem[2];
    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length) IncreaseArray(items, item);
        else items[Count] = item;
        Count++;
    }

    private void IncreaseArray(TodoItem[] items, TodoItem item)
    {
        var larger = new TodoItem[items.Length * 2];
        items.CopyTo(larger, 0);
        larger[Count] = item;
        this.items = larger;
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentException("Задача не найдена.");
        return items[index];
    }

    public void Delete(int index)
    {
        GetItem(index);
        Count--;
        Array.Copy(items, index + 1, items, index, Count - index);
        Array.Clear(items, Count, 1);
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        void Row(string index, string text, string status, string date)
        {
            if (showIndex) Console.Write($"{index,-8}");
            Console.Write($"{text,-35}");
            if (showDone) Console.Write($"{status,-15}");
            if (showDate) Console.Write(date);
            Console.WriteLine();
        }

        Row("Индекс", "Текст", "Статус", "Дата изменения");
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = items[i];
            Row(i.ToString(), item.Preview, item.StatusText, item.DateText);
        }
    }
}
