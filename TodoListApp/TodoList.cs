using System.Collections;

namespace TodoListApp;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items;

    public TodoList() : this(new List<TodoItem>())
    {
    }

    internal TodoList(List<TodoItem> items)
    {
        this.items = items;
    }

    public int Count => items.Count;
    public TodoItem this[int index] => items[index];

    public TodoItem GetItem(int index) => this[index];
    public void Add(TodoItem item) => items.Add(item);
    public void Insert(int index, TodoItem item) => items.Insert(index, item);
    public void Delete(int index) => items.RemoveAt(index);
    public void Update(int index, string text, DateTime? lastUpdate = null) =>
        this[index].UpdateText(text, lastUpdate);
    public void SetStatus(int index, TodoStatus status, DateTime? lastUpdate = null) =>
        this[index].SetStatus(status, lastUpdate);

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Задач пока нет.");
            return;
        }

        Console.WriteLine(FormatRow("Индекс", "Текст задачи", "Статус", "Изменена"));
        int index = 1;
        foreach (TodoItem item in this)
        {
            Console.WriteLine(FormatRow(
                index.ToString(), item.GetShortText(), item.Status.ToString(),
                item.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss")));
            index++;
        }

        string FormatRow(string index, string text, string status, string date) =>
            (showIndex ? $"{index,6} | " : "") + $"{text,-33}" +
            (showStatus ? $" | {status,-10}" : "") + (showDate ? $" | {date}" : "");
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
