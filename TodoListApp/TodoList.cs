using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList
    {
        private const int InitialCapacity = 2;

        private TodoItem[] items = new TodoItem[InitialCapacity];
        private int count = 0;

        public int Count => count;

        public void Add(TodoItem item)
        {
            if (count >= items.Length)
            {
                items = IncreaseArray(items, item);
                return;
            }

            items[count] = item;
            count++;
        }

        public void Delete(int index)
        {
            if (!IsValidIndex(index))
            {
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }

            count--;
            items[count] = null;
        }

        public TodoItem GetItem(int index)
        {
            return IsValidIndex(index) ? items[index] : null;
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            int indexWidth = Math.Max(2, (count - 1).ToString().Length);
            const int textWidth = 33;
            const int statusWidth = 11;

            if (showIndex || showDone || showDate)
            {
                List<string> header = new List<string>();
                if (showIndex) header.Add("№".PadRight(indexWidth));
                header.Add("Задача".PadRight(textWidth));
                if (showDone) header.Add("Статус".PadRight(statusWidth));
                if (showDate) header.Add("Изменено");
                Console.WriteLine(string.Join(" | ", header));
            }

            for (int i = 0; i < count; i++)
            {
                List<string> columns = new List<string>();

                if (showIndex)
                {
                    columns.Add(i.ToString().PadRight(indexWidth));
                }

                columns.Add(FormatShortText(items[i].Text).PadRight(textWidth));

                if (showDone)
                {
                    columns.Add((items[i].IsDone ? "сделано" : "не сделано").PadRight(statusWidth));
                }

                if (showDate)
                {
                    columns.Add(items[i].LastUpdate.ToString("dd.MM.yyyy HH:mm"));
                }

                Console.WriteLine(string.Join(" | ", columns).TrimEnd());
            }
        }

        private bool IsValidIndex(int index)
        {
            return index >= 0 && index < count;
        }

        private TodoItem[] IncreaseArray(TodoItem[] oldItems, TodoItem newItem)
        {
            TodoItem[] newItems = new TodoItem[oldItems.Length * 2];

            for (int i = 0; i < count; i++)
            {
                newItems[i] = oldItems[i];
            }

            newItems[count] = newItem;
            count++;
            return newItems;
        }

        private static string FormatShortText(string text)
        {
            string singleLine = text.Replace("\r", " ").Replace("\n", " ");
            return singleLine.Length > 30 ? singleLine.Substring(0, 30) + "..." : singleLine;
        }
    }
}
