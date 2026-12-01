using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp;

/// <summary>
/// Коллекция задач на основе List&lt;TodoItem&gt; с индексатором и итератором.
/// </summary>
public class TodoList : IEnumerable<TodoItem>
{
    private const int ShortTextLength = 30;
    private const string Ellipsis = "...";
    private const string ColumnSeparator = " | ";
    private const string DateFormat = "dd.MM.yyyy HH:mm";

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

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        int columnCount = 1 + (showIndex ? 1 : 0) + (showDone ? 1 : 0) + (showDate ? 1 : 0);

        string[] headers = new string[columnCount];
        int column = 0;

        if (showIndex)
        {
            headers[column++] = "#";
        }

        headers[column++] = "Задача";

        if (showDone)
        {
            headers[column++] = "Статус";
        }

        if (showDate)
        {
            headers[column] = "Обновлено";
        }

        string[][] rows = new string[_items.Count][];

        for (int i = 0; i < _items.Count; i++)
        {
            TodoItem item = _items[i];
            string[] cells = new string[columnCount];
            int cell = 0;

            if (showIndex)
            {
                cells[cell++] = i.ToString();
            }

            cells[cell++] = ShortenText(item.Text);

            if (showDone)
            {
                cells[cell++] = item.StatusText;
            }

            if (showDate)
            {
                cells[cell] = item.LastUpdate.ToString(DateFormat);
            }

            rows[i] = cells;
        }

        PrintTable(headers, rows);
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

    private static string ShortenText(string text)
    {
        string singleLine = text.Replace('\r', ' ').Replace('\n', ' ');

        if (singleLine.Length <= ShortTextLength)
        {
            return singleLine;
        }

        return singleLine[..ShortTextLength] + Ellipsis;
    }

    private static void PrintTable(string[] headers, string[][] rows)
    {
        int[] widths = new int[headers.Length];

        for (int i = 0; i < headers.Length; i++)
        {
            widths[i] = headers[i].Length;
        }

        foreach (string[] row in rows)
        {
            for (int i = 0; i < row.Length; i++)
            {
                widths[i] = Math.Max(widths[i], row[i].Length);
            }
        }

        PrintTableRow(headers, widths);

        int totalWidth = 0;

        for (int i = 0; i < widths.Length; i++)
        {
            totalWidth += widths[i];
        }

        totalWidth += ColumnSeparator.Length * (widths.Length - 1);
        Console.WriteLine(new string('-', totalWidth));

        foreach (string[] row in rows)
        {
            PrintTableRow(row, widths);
        }
    }

    private static void PrintTableRow(string[] cells, int[] widths)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            Console.Write(cells[i].PadRight(widths[i]));

            if (i < cells.Length - 1)
            {
                Console.Write(ColumnSeparator);
            }
        }

        Console.WriteLine();
    }
}