using System;
using System.Collections.Generic;

public class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private const int IndexOffset = 1;
    private const string DateFormat = "dd.MM.yyyy HH:mm";
    private const string StatusDone = "сделано";
    private const string StatusNotDone = "не сделано";
    private const string ColumnSeparator = " | ";

    private TodoItem[] items;
    private int count;

    public int Count => count;

    public TodoList()
    {
        items = new TodoItem[InitialCapacity];
        count = 0;
    }

    public void Add(TodoItem item)
    {
        if (count >= items.Length)
        {
            items = IncreaseArray(items, item);
        }
        else
        {
            items[count] = item;
        }
        count++;
    }

    public bool Delete(int index)
    {
        if (index < 0 || index >= count)
        {
            return false;
        }

        for (int i = index; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        count--;
        items[count] = null!;
        return true;
    }

    public TodoItem? GetItem(int index)
    {
        if (index < 0 || index >= count)
        {
            return null;
        }

        return items[index];
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        List<string> headers = new List<string>();
        List<string[]> rows = new List<string[]>();

        if (showIndex) headers.Add("Индекс");
        headers.Add("Задача");
        if (showDone) headers.Add("Статус");
        if (showDate) headers.Add("Дата изменения");

        for (int i = 0; i < count; i++)
        {
            TodoItem current = items[i];
            List<string> cells = new List<string>();

            if (showIndex) cells.Add((i + IndexOffset).ToString());
            cells.Add(current.GetFormattedPreview());
            if (showDone) cells.Add(current.IsDone ? StatusDone : StatusNotDone);
            if (showDate) cells.Add(current.LastUpdate.ToString(DateFormat));

            rows.Add(cells.ToArray());
        }

        PrintTable(headers.ToArray(), rows);
    }

    private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
    {
        int newCapacity = items.Length * GrowthFactor;
        TodoItem[] newItems = new TodoItem[newCapacity];

        for (int i = 0; i < items.Length; i++)
        {
            newItems[i] = items[i];
        }

        newItems[items.Length] = item;
        return newItems;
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