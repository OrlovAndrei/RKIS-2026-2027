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

    public void Add(TodoItem item) => items.Add(item);
    public void Delete(int index) => items.RemoveAt(index);

    public void Insert(int index, TodoItem item) => items.Insert(index, item);
    public void Update(int index, string text, DateTime? time = null) => this[index].UpdateText(text, time);
    public void SetStatus(int index, TodoStatus status, DateTime? time = null) => this[index].SetStatus(status, time);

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
