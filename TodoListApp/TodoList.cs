public class TodoList
{
    private readonly List<TodoItem> items = new();
    public int Count => items.Count;
    public TodoItem this[int index] => items[index];

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items) yield return item;
    }

    public void Update(int index, string text)
    {
        items[index].UpdateText(text);
        FileManager.SaveTodos(this, FileManager.TodoPath);
    }

    internal void AddLoaded(TodoItem item) => items.Add(item);

    public void Add(TodoItem item)
    {
        items.Add(item);
        FileManager.SaveTodos(this, FileManager.TodoPath);
    }

    public void Delete(int index)
    {
        items.RemoveAt(index);
        FileManager.SaveTodos(this, FileManager.TodoPath);
    }

    public void SetStatus(int index, TodoStatus status)
    {
        items[index].SetStatus(status);
        FileManager.SaveTodos(this, FileManager.TodoPath);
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
