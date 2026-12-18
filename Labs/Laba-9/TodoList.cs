public sealed class TodoList
{
    private readonly List<TodoItem> items = new();
    public int Count => items.Count;
    public TodoItem this[int index] => GetItem(index);

    public void Add(TodoItem item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        items.Add(item);
    }

    public void Delete(int index)
    {
        GetItem(index);
        items.RemoveAt(index);
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentException("Неверный индекс задачи.");
        return items[index];
    }

    public void SetStatus(int index, TodoStatus status) => GetItem(index).SetStatus(status);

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
            if (showDone) cells.Add(item.Status.ToString());
            if (showDate) cells.Add(item.LastUpdate.ToString("g"));
            Console.WriteLine(Row(cells));
        }
    }

    
    public IEnumerable<TodoItem> Enumerate()
    {
        foreach (TodoItem item in items) yield return item;
    }
    public TodoList Copy()
    {
        var result = new TodoList();
        for (int i = 0; i < Count; i++) result.Add(GetItem(i).Copy());
        return result;
    }
}
