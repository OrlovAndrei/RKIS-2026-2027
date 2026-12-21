using System;
using System.Collections.Generic;

// Список задач на основе обычного массива, который сам увеличивается при переполнении
public class TodoList
{
    private TodoItem[] items = new TodoItem[2];
    private int count = 0;

    // Сколько задач сейчас в списке (а не размер массива)
    public int Count
    {
        get { return count; }
    }

    // Добавляет задачу; если массив заполнен — увеличивает его
    public void Add(TodoItem item)
    {
        if (count == items.Length)
        {
            items = IncreaseArray(items, item);
        }
        else
        {
            items[count] = item;
        }

        count++;
    }

    // Удаляет задачу по индексу (с 0), сдвигая остальные влево
    public void Delete(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index));

        for (int i = index; i < count - 1; i++)
            items[i] = items[i + 1];

        items[count - 1] = null!;
        count--;
    }

    // Возвращает задачу по индексу (с 0)
    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return items[index];
    }

    // Выводит задачи таблицей; колонки зависят от флагов (колонка "Задача" есть всегда)
    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        const int indexWidth = 4;
        const int textWidth = 30;   // длина обрезанного текста задачи
        const int statusWidth = 12; // длина "Не выполнено"
        const int dateWidth = 19;   // длина "dd.MM.yyyy HH:mm:ss"

        // Заголовок
        List<string> header = new List<string>();
        if (showIndex) header.Add("№".PadRight(indexWidth));
        header.Add("Задача".PadRight(textWidth));
        if (showDone) header.Add("Статус".PadRight(statusWidth));
        if (showDate) header.Add("Дата".PadRight(dateWidth));

        string headerLine = string.Join(" | ", header);
        Console.WriteLine(headerLine);
        Console.WriteLine(new string('-', headerLine.Length));

        // Строки
        for (int i = 0; i < count; i++)
        {
            TodoItem item = items[i];
            List<string> row = new List<string>();

            if (showIndex) row.Add((i + 1).ToString().PadRight(indexWidth));
            row.Add(item.GetShortText().PadRight(textWidth));
            if (showDone) row.Add(item.GetStatusText().PadRight(statusWidth));
            if (showDate) row.Add(item.GetDateText().PadRight(dateWidth));

            Console.WriteLine(string.Join(" | ", row));
        }
    }

    // Создаёт массив вдвое больше, копирует в него задачи и кладёт новую задачу следом.
    // Возвращает новый массив. Используется только внутри класса.
    private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
    {
        TodoItem[] bigger = new TodoItem[items.Length * 2];

        for (int i = 0; i < items.Length; i++)
            bigger[i] = items[i];

        bigger[items.Length] = item;
        return bigger;
    }
}