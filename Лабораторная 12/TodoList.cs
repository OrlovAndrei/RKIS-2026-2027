using System.Collections;

namespace TodoListApp.Models;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;

    public int Count => _items.Count;
    public TodoItem this[int index] => _items[index];

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
        OnTodoAdded?.Invoke(item);
    }

    public TodoItem Delete(int index)
    {
        TodoItem item = GetItem(index);
        _items.RemoveAt(index);
        OnTodoDeleted?.Invoke(item);
        return item;
    }

    public void Insert(int index, TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Insert(index, item);
        OnTodoAdded?.Invoke(item);
    }

    public void Update(int index, string newText)
    {
        TodoItem item = GetItem(index);
        item.UpdateText(newText);
        OnTodoUpdated?.Invoke(item);
    }

    public void SetStatus(int index, TodoStatus status)
    {
        TodoItem item = GetItem(index);
        item.SetStatus(status);
        OnStatusChanged?.Invoke(item);
    }

    public void Restore(int index, string text, TodoStatus status, DateTime lastUpdate)
    {
        TodoItem item = GetItem(index);
        item.Restore(text, status, lastUpdate);
        OnTodoUpdated?.Invoke(item);
    }

    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= _items.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Задача с таким индексом не найдена.");

        return _items[index];
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        for (int i = 0; i < _items.Count; i++)
        {
            TodoItem item = _items[i];
            var parts = new List<string>();
            if (showIndex) parts.Add(i.ToString());
            parts.Add(item.Text.Replace("\n", " "));
            if (showStatus) parts.Add(item.Status.ToString());
            if (showDate) parts.Add(item.LastUpdate.ToString("yyyy-MM-dd HH:mm"));
            Console.WriteLine(string.Join(" | ", parts));
        }
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in _items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
