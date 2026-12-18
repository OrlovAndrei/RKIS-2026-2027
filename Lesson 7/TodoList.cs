using System.Collections;

namespace TodoList;

internal sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items;
    public int Count => _items.Count;
    public TodoItem this[int index] => _items[index];
    public TodoList(List<TodoItem>? items = null) => _items = items ?? new();

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;
    public event Action? OnRestored;

    public void Add(TodoItem item) { _items.Add(item); OnTodoAdded?.Invoke(item); }
    public bool Delete(int index)
    {
        if (index < 0 || index >= Count) return false;
        var item = _items[index]; _items.RemoveAt(index); OnTodoDeleted?.Invoke(item); return true;
    }
    public bool Update(int index, string text)
    {
        if (index < 0 || index >= Count || string.IsNullOrWhiteSpace(text)) return false;
        _items[index].Text = text; _items[index].LastUpdate = DateTime.Now;
        OnTodoUpdated?.Invoke(_items[index]); return true;
    }
    public bool SetStatus(int index, TodoStatus status)
    {
        if (index < 0 || index >= Count) return false;
        _items[index].Status = status; _items[index].LastUpdate = DateTime.Now;
        OnStatusChanged?.Invoke(_items[index]); return true;
    }
    public List<TodoItem> Snapshot() => _items.Select(x => x.Copy()).ToList();
    public void Restore(IEnumerable<TodoItem> items)
    {
        var copies = items.Select(x => x.Copy()).ToList();
        _items.Clear(); _items.AddRange(copies); OnRestored?.Invoke();
    }
    public IEnumerator<TodoItem> GetEnumerator() { foreach (var item in _items) yield return item; }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
