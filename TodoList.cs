using System;

namespace TodoListApp;

public sealed class TodoList
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private const string IndexTitle = "Индекс";
    private const string Separator = " | ";
    private TodoItem[] _items = new TodoItem[InitialCapacity];
    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        if (Count == _items.Length)
            IncreaseArray(_items, item);
        else
            _items[Count] = item;
        Count++;
    }

    private void IncreaseArray(TodoItem[] items, TodoItem item)
    {
        var expanded = new TodoItem[checked(items.Length * GrowthFactor)];
        for (int i = 0; i < items.Length; i++)
            expanded[i] = items[i];

        expanded[items.Length] = item;
        _items = expanded;
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index));
    }

    public TodoItem GetItem(int index)
    {
        CheckIndex(index);
        return _items[index];
    }

    // В перечне методов лекции 6 также встречается написание GerItem.
    public TodoItem GerItem(int index) => GetItem(index);

    public void Delete(int index)
    {
        CheckIndex(index);
        for (int i = index; i < Count - 1; i++)
            _items[i] = _items[i + 1];

        Count--;
        Array.Clear(_items, Count, 1);
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        int indexWidth = Math.Max(IndexTitle.Length, (Count - 1).ToString().Length);
        string header = showIndex ? IndexTitle.PadRight(indexWidth) + Separator : "";
        header += "Задача".PadRight(TodoItem.TextWidth);
        if (showDone)
            header += Separator + "Статус".PadRight(TodoItem.StatusWidth);
        if (showDate)
            header += Separator + "Последнее изменение";

        Console.WriteLine(header.TrimEnd());
        Console.WriteLine(new string('-', header.Length));
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = _items[i];
            string prefix = showIndex ? i.ToString().PadRight(indexWidth) + Separator : "";
            string row;
            if (showDone && showDate)
                row = item.GetShortInfo();
            else
            {
                row = item.GetPreview().PadRight(TodoItem.TextWidth);
                if (showDone)
                    row += Separator + item.Status;
                if (showDate)
                    row += Separator + item.DisplayDate;
            }
            Console.WriteLine(prefix + row.TrimEnd());
        }
    }
}
