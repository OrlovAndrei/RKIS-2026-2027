using System;

namespace TodoListApp;

/// <summary>
/// Вывод списка задач в виде таблицы. Отвечает только за представление данных.
/// </summary>
public static class TodoListView
{
    private const int ShortTextLength = 30;
    private const string Ellipsis = "...";
    private const string ColumnSeparator = " | ";
    private const string DateFormat = "dd.MM.yyyy HH:mm";

    public static void Print(TodoList todos, bool showIndex, bool showStatus, bool showDate)
    {
        ArgumentNullException.ThrowIfNull(todos);

        if (todos.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        int columnCount = 1 + (showIndex ? 1 : 0) + (showStatus ? 1 : 0) + (showDate ? 1 : 0);

        string[] headers = new string[columnCount];
        int column = 0;

        if (showIndex)
        {
            headers[column++] = "#";
        }

        headers[column++] = "Задача";

        if (showStatus)
        {
            headers[column++] = "Статус";
        }

        if (showDate)
        {
            headers[column] = "Обновлено";
        }

        string[][] rows = new string[todos.Count][];

        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos[i];
            string[] cells = new string[columnCount];
            int cell = 0;

            if (showIndex)
            {
                cells[cell++] = i.ToString();
            }

            cells[cell++] = ShortenText(item.Text);

            if (showStatus)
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