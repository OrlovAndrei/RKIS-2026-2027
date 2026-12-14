class TodoList(List<TodoItem> tasks) : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items = tasks;
    public TodoList() : this(new List<TodoItem>()) { }
    public int Count => items.Count;
    public TodoItem this[int index] => index >= 0 && index < Count
        ? items[index] : throw new ArgumentException("Задача не найдена.");

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items) yield return item;
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;

    public void Add(TodoItem item) => Insert(Count, item);

    public void Insert(int index, TodoItem item)
    {
        items.Insert(index, item);
        OnTodoAdded?.Invoke(item);
    }

    public void Delete(int index)
    {
        TodoItem removed = this[index];
        items.RemoveAt(index);
        OnTodoDeleted?.Invoke(removed);
    }

    public void Update(int index, string text, DateTime? time = null)
    {
        TodoItem item = this[index];
        item.UpdateText(text, time);
        OnTodoUpdated?.Invoke(item);
    }

    public void SetStatus(int index, TodoStatus status, DateTime? time = null)
    {
        TodoItem item = this[index];
        item.SetStatus(status, time);
        OnStatusChanged?.Invoke(item);
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        void Row(string index, string text, string status, string date)
        {
            if (showIndex) Console.Write($"{index,-8}");
            Console.Write($"{text,-35}");
            if (showStatus) Console.Write($"{status,-15}");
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
