using System.Collections;
using System.Globalization;

namespace TodoListApp;

internal class TodoList : IEnumerable<TodoItem>
{
    private const int IndexWidth = 6;
    private const int StatusWidth = 12;

    private readonly List<TodoItem> items = new();

    public int Count => items.Count;
    public TodoItem? this[int index] => index >= 0 && index < Count ? items[index] : null;

    public void Add(TodoItem item)
    {
        items.Add(item);
    }

    public bool Delete(int index)
    {
        if (this[index] == null)
        {
            return false;
        }

        items.RemoveAt(index);
        return true;
    }

    public TodoItem? GetItem(int index)
    {
        return this[index];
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

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        PrintTaskRow("Задача", showIndex ? "Индекс" : null,
            showDone ? "Статус" : null, showDate ? "Изменена" : null);

        int index = 0;
        foreach (TodoItem item in this)
        {
            PrintTaskRow(item.GetPreview(), showIndex ? index.ToString() : null,
                showDone ? item.StatusText : null, showDate ? item.DateText : null);
            index++;
        }
    }

    private static void PrintTaskRow(string text, string? index, string? status, string? date)
    {
        if (index != null)
        {
            Console.Write($"{index,IndexWidth} | ");
        }

        Console.Write(text);
        if (status != null || date != null)
        {
            int spaces = TodoItem.PreviewWidth - new StringInfo(text).LengthInTextElements;
            Console.Write(new string(' ', spaces));
        }

        if (status != null)
        {
            Console.Write($" | {status,-StatusWidth}");
        }

        if (date != null)
        {
            Console.Write($" | {date}");
        }

        Console.WriteLine();
    }
}
