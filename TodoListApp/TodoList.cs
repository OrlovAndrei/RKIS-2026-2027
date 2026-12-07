using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp;

/// <summary>
/// Коллекция задач на основе List&lt;TodoItem&gt; с индексатором и итератором.
/// </summary>
public class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> _items = new();

    public event Action<TodoItem>? OnTodoAdded;

    public event Action<TodoItem>? OnTodoDeleted;

    public event Action<TodoItem>? OnTodoUpdated;

    public event Action<TodoItem>? OnStatusChanged;

    public int Count => _items.Count;

    public TodoItem this[int index]
    {
        get
        {
            EnsureIndex(index);
            return _items[index];
        }
    }

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
        OnTodoAdded?.Invoke(item);
    }

    public void Delete(int index)
    {
        EnsureIndex(index);

        TodoItem deletedItem = _items[index];
        _items.RemoveAt(index);
        OnTodoDeleted?.Invoke(deletedItem);
    }

    public void Insert(int index, TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (index < 0 || index > _items.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                $"Индекс должен быть от 0 до {_items.Count}.");
        }

        _items.Insert(index, item);
        OnTodoAdded?.Invoke(item);
    }

    public TodoItem GetItem(int index)
    {
        return this[index];
    }

    public void SetStatus(int index, TodoStatus status)
    {
        EnsureIndex(index);
        _items[index].SetStatus(status);
        OnStatusChanged?.Invoke(_items[index]);
    }

    public void UpdateText(int index, string newText)
    {
        EnsureIndex(index);
        _items[index].UpdateText(newText);
        OnTodoUpdated?.Invoke(_items[index]);
    }

    public void RestoreItem(int index, string text, TodoStatus status, DateTime lastUpdate)
    {
        EnsureIndex(index);
        _items[index].RestoreState(text, status, lastUpdate);
        OnTodoUpdated?.Invoke(_items[index]);
    }

    public void RestoreStatus(int index, TodoStatus status, DateTime lastUpdate)
    {
        EnsureIndex(index);
        _items[index].RestoreState(_items[index].Text, status, lastUpdate);
        OnStatusChanged?.Invoke(_items[index]);
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in _items)
        {
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void EnsureIndex(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                $"Индекс должен быть от 0 до {_items.Count - 1}.");
        }
    }
}