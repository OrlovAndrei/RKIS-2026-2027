using System.Globalization;

namespace TodoListApp;

internal class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private const int IndexWidth = 6;
    private const int StatusWidth = 12;

    private TodoItem?[] items = new TodoItem?[InitialCapacity];

    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
        {
            IncreaseArray();
        }

        items[Count] = item;
        Count++;
    }

    public bool Delete(int index)
    {
        if (GetItem(index) == null)
        {
            return false;
        }

        for (int i = index; i < Count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        Count--;
        items[Count] = null;
        return true;
    }

    public TodoItem? GetItem(int index)
    {
        return index >= 0 && index < Count ? items[index] : null;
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

        for (int i = 0; i < Count; i++)
        {
            TodoItem item = items[i]!;
            PrintTaskRow(item.GetPreview(), showIndex ? i.ToString() : null,
                showDone ? item.StatusText : null, showDate ? item.DateText : null);
        }
    }

    private void IncreaseArray()
    {
        var bigger = new TodoItem?[items.Length * GrowthFactor];
        for (int i = 0; i < Count; i++)
        {
            bigger[i] = items[i];
        }

        items = bigger;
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
