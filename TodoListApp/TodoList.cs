using System.Collections;

namespace TodoListApp;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items;
    private readonly string? filePath;

    public TodoList() : this(new List<TodoItem>())
    {
    }

    internal TodoList(List<TodoItem> items, string? filePath = null)
    {
        this.items = items;
        this.filePath = filePath;
    }

    public int Count => items.Count;
    public TodoItem this[int index] => items[index];

    public TodoItem GetItem(int index) => this[index];
    public void Add(TodoItem item) => Insert(items.Count, item);

    public void Insert(int index, TodoItem item)
    {
        items.Insert(index, item);
        SaveOrRevert(() => items.RemoveAt(index));
    }

    public void Delete(int index)
    {
        TodoItem item = items[index];
        items.RemoveAt(index);
        SaveOrRevert(() => items.Insert(index, item));
    }

    public void Update(int index, string text, DateTime? lastUpdate = null)
    {
        TodoItem item = this[index];
        string oldText = item.Text;
        DateTime oldDate = item.LastUpdate;
        item.UpdateText(text, lastUpdate);
        SaveOrRevert(() => item.UpdateText(oldText, oldDate));
    }

    public void SetStatus(int index, TodoStatus status, DateTime? lastUpdate = null)
    {
        TodoItem item = this[index];
        TodoStatus oldStatus = item.Status;
        DateTime oldDate = item.LastUpdate;
        item.SetStatus(status, lastUpdate);
        SaveOrRevert(() => item.SetStatus(oldStatus, oldDate));
    }

    private void SaveOrRevert(Action revert)
    {
        if (filePath is null)
            return;
        try
        {
            FileManager.SaveTodos(this, filePath);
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
