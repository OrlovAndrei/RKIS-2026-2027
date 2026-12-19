using System.Collections;
namespace TodoListApp.Models;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();
    public int Count => _items.Count;
    public TodoItem this[int index] => GetItem(index);
    public void Add(TodoItem item) => _items.Add(item ?? throw new ArgumentNullException(nameof(item)));

    public void Delete(int index)
    {
        ValidateIndex(index);
        _items.RemoveAt(index);
    }

    public TodoItem GetItem(int index)
    {
        ValidateIndex(index);
        return _items[index];
    }

    public void SetStatus(int index, TodoStatus status) => GetItem(index).SetStatus(status);
    public void Update(int index, string text) => GetItem(index).UpdateText(text);

    public IEnumerable<TodoItem> Enumerate()
    {
        foreach (var item in _items) yield return item;
    }

    public TodoList Clone()
    {
        var copy = new TodoList();
        foreach (var item in _items) copy.Add(item.Clone());
        return copy;
    }

    public void ReplaceWith(TodoList source)
    {
        _items.Clear();
        foreach (var item in source) _items.Add(item.Clone());
    }

    public IEnumerator<TodoItem> GetEnumerator() => Enumerate().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= _items.Count) throw new ArgumentOutOfRangeException(nameof(index), "Задачи с таким индексом нет.");
    }
}