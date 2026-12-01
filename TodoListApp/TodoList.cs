using System;

namespace TodoListApp;

/// <summary>
/// Коллекция задач с динамическим массивом и выводом в виде таблицы.
/// </summary>
public class TodoList
{
    private const int InitialCapacity = 2;
    private const int ShortTextLength = 30;
    private const string Ellipsis = "...";
    private const string ColumnSeparator = " | ";
    private const string DateFormat = "dd.MM.yyyy HH:mm";

    private TodoItem[] _items;
    private int _count;

    public TodoList()
    {
        _items = new TodoItem[InitialCapacity];
    }

    public int Count => _count;

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_count == _items.Length)
        {
            _items = IncreaseArray(_items, item);
        }
        else
        {
            _items[_count] = item;
        }

        _count++;
    }

    public void Delete(int index)
    {
        EnsureIndex(index);

        for (int i = index; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _count--;
        _items[_count] = null!;
    }

    public TodoItem GetItem(int index)
    {
        EnsureIndex(index);
        return _items[index];
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (_count == 0)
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

        string[][] rows = new string[_count][];

        for (int i = 0; i < _count; i++)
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

    private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
    {
        TodoItem[] expandedItems = new TodoItem[items.Length * 2];

        for (int i = 0; i < _count; i++)
        {
            expandedItems[i] = items[i];
        }

        expandedItems[_count] = item;

        return expandedItems;
    }

    private void EnsureIndex(int index)
    {
        if (index < 0 || index >= _count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                $"Индекс должен быть от 0 до {_count - 1}.");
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