using System;
using System.Collections;
using System.Collections.Generic;

public class TodoList : IEnumerable<TodoItem>
{
    private const int IndexOffset = 1;
    private const string DateFormat = "dd.MM.yyyy HH:mm";
    private const string ColumnSeparator = " | ";

    private List<TodoItem> items;

    public int Count => items.Count;

    public TodoItem this[int index]
    {
        get => items[index];
        set => items[index] = value;
    }

    public TodoList()
    {
        items = new List<TodoItem>();
    }

    public void Add(TodoItem item)
    {
        items.Add(item);
    }

    public bool Delete(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            return false;
        }

        items.RemoveAt(index);
        return true;
    }

    public TodoItem? GetItem(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            return null;
        }

        return items[index];
    }

    public bool SetStatus(int index, TodoStatus status)
    {
        TodoItem? item = GetItem(index);
        if (item == null)
        {
            return false;
        }

        item.SetStatus(status);
        return true;
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items)
        {
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void View(bool showIndex, bool showStatus, bool showDate)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        List<string> headers = new List<string>();
        List<string[]> rows = new List<string[]>();

        if (showIndex) headers.Add("Индекс");
        headers.Add("Задача");
        if (showStatus) headers.Add("Статус");
        if (showDate) headers.Add("Дата изменения");

        int index = 0;
        foreach (TodoItem current in this)
        {
            List<string> cells = new List<string>();

            if (showIndex) cells.Add((index + IndexOffset).ToString());
            cells.Add(current.GetFormattedPreview());
            if (showStatus) cells.Add(current.GetStatusText());
            if (showDate) cells.Add(current.LastUpdate.ToString(DateFormat));

            rows.Add(cells.ToArray());
            index++;
        }

        PrintTable(headers.ToArray(), rows);
    }

    private void PrintTable(string[] headers, List<string[]> rows)
    {
        int columnCount = headers.Length;
        int[] widths = new int[columnCount];

        for (int col = 0; col < columnCount; col++)
        {
            widths[col] = headers[col].Length;
            foreach (string[] row in rows)
            {
                if (row[col].Length > widths[col])
                {
                    widths[col] = row[col].Length;
                }
            }
        }

        PrintTableRow(headers, widths);

        string[] separatorCells = new string[columnCount];
        for (int col = 0; col < columnCount; col++)
        {
            separatorCells[col] = new string('-', widths[col]);
        }
        Console.WriteLine(string.Join("-+-", separatorCells));

        foreach (string[] row in rows)
        {
            PrintTableRow(row, widths);
        }
    }

    private void PrintTableRow(string[] cells, int[] widths)
    {
        string[] padded = new string[cells.Length];
        for (int col = 0; col < cells.Length; col++)
        {
            padded[col] = cells[col].PadRight(widths[col]);
        }

        Console.WriteLine(string.Join(ColumnSeparator, padded));
    }
}