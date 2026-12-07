using System;
using System.Collections.Generic;

public class TodoList
{

    private List<TodoItem> _items = new List<TodoItem>();

    public int Count => _items.Count;


    public TodoItem this[int index]
    {
        get => _items[index];
        set => _items[index] = value;
    }


    public IEnumerable<TodoItem> GetItems()
    {
        foreach (var item in _items)
        {
            yield return item;
        }
    }

    public void Add(TodoItem item) => _items.Add(item);

    public void Delete(int index)
    {
        int i = index - 1;
        if (i >= 0 && i < _items.Count)
        {
            _items.RemoveAt(i);
            Console.WriteLine("Задача удалена.");
        }
        else Console.WriteLine("Задачи нет.");
    }

    public TodoItem GetItem(int index)
    {
        int i = index - 1;
        return (i >= 0 && i < _items.Count) ? _items[i] : null;
    }


    public void SetStatus(int index, TodoStatus status)
    {
        TodoItem item = GetItem(index);
        if (item != null)
        {
            item.Status = status;
            item.LastUpdate = DateTime.Now;
        }
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (_items.Count == 0) { Console.WriteLine("Список задач пуст."); return; }

        string header = (showIndex ? "№  " : "") + "Задача".PadRight(35) +
                        (showDone ? "Статус".PadRight(15) : "") +
                        (showDate ? "Дата изменения" : "");

        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        for (int i = 0; i < _items.Count; i++)
        {
            var t = _items[i];
            string shortText = t.Text.Replace("\r", "").Replace("\n", " ").Trim();
            if (shortText.Length > 30) shortText = shortText.Substring(0, 30) + "...";

            
            string row = (showIndex ? (i + 1).ToString().PadRight(3) : "") +
                         shortText.PadRight(35) +
                         (showDone ? t.Status.ToString().PadRight(15) : "") +
                         (showDate ? t.LastUpdate.ToString("dd.MM.yyyy HH:mm") : "");

            Console.WriteLine(row);
        }
    }
}