public sealed class TodoList
{
    private TodoItem[] items = new TodoItem[4];
    private int count;
    public int Count => count;
    

    public void Add(TodoItem item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        if (count == items.Length) IncreaseArray(items, item);
        items[count++] = item;
    }

    public void Delete(int index)
    {
        GetItem(index);
        for (int i = index; i < count - 1; i++) items[i] = items[i + 1];
        items[--count] = null!;
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentException("Неверный индекс задачи.");
        return items[index];
    }

    

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        var widths = new List<int>();
        if (showIndex) widths.Add(6);
        widths.Add(33);
        if (showDone) widths.Add(15);
        if (showDate) widths.Add(19);
        string Row(IEnumerable<string> cells) => string.Join(" | ", cells.Select((s, i) => s.PadRight(widths[i])));
        var headings = new List<string>();
        if (showIndex) headings.Add("Индекс");
        headings.Add("Задача");
        if (showDone) headings.Add("Статус");
        if (showDate) headings.Add("Обновлена");
        Console.WriteLine(Row(headings));
        for (int index = 0; index < Count; index++)
        {
            TodoItem item = GetItem(index);
            var cells = new List<string>();
            if (showIndex) cells.Add(index.ToString());
            string text = item.Text.Replace('\n', ' ');
            cells.Add(text.Length > 30 ? text[..30] + "..." : text);
            if (showDone) cells.Add((item.IsDone ? "выполнена" : "не выполнена"));
            if (showDate) cells.Add(item.LastUpdate.ToString("g"));
            Console.WriteLine(Row(cells));
        }
    }

    private void IncreaseArray(TodoItem[] current, TodoItem item)
    {
        var larger = new TodoItem[current.Length * 2];
        Array.Copy(current, larger, count);
        items = larger;
    }
    
    public TodoList Copy()
    {
        var result = new TodoList();
        for (int i = 0; i < Count; i++) result.Add(GetItem(i).Copy());
        return result;
    }
}
