using System.Collections;

namespace TodoListApp;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items;

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;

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
    public void Add(TodoItem item) => Insert(items.Count, item);

    public void Insert(int index, TodoItem item)
    {
        items.Insert(index, item);
        NotifyOrRevert(OnTodoAdded, item, () => items.RemoveAt(index));
    }

    public void Delete(int index)
    {
        TodoItem item = items[index];
        items.RemoveAt(index);
        NotifyOrRevert(OnTodoDeleted, item, () => items.Insert(index, item));
    }

    public void Update(int index, string text, DateTime? lastUpdate = null)
    {
        TodoItem item = this[index];
        string oldText = item.Text;
        DateTime oldDate = item.LastUpdate;
        item.UpdateText(text, lastUpdate);
        NotifyOrRevert(OnTodoUpdated, item, () => item.UpdateText(oldText, oldDate));
    }

    public void SetStatus(int index, TodoStatus status, DateTime? lastUpdate = null)
    {
        TodoItem item = this[index];
        TodoStatus oldStatus = item.Status;
        DateTime oldDate = item.LastUpdate;
        item.SetStatus(status, lastUpdate);
        NotifyOrRevert(OnStatusChanged, item, () => item.SetStatus(oldStatus, oldDate));
    }

    private static void NotifyOrRevert(Action<TodoItem>? notification, TodoItem item, Action revert)
    {
        try
        {
            notification?.Invoke(item);
        }
        catch
        {
            revert();
            throw;
        }
    }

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
