using System;

namespace TodoListApp
{
    public class TodoList
    {
        private TodoItem[] items;
        private int count;

        public int Count => count;

        public TodoList()
        {
            items = new TodoItem[10]; // Начальный размер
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

        public void Delete(int index)
        {
            if (index >= 0 && index < count)
            {
                for (int i = index; i < count - 1; i++)
                {
                    items[i] = items[i + 1];
                }
                items[count - 1] = null;
                count--;
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс.");
            }
        }

        public TodoItem GetItem(int index)
        {
            if (index >= 0 && index < count)
            {
                return items[index];
            }
            return null; 
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            // Заголовок таблицы
            if (showIndex) Console.Write($"{"IDX",-5} | ");
            Console.Write($"{"ЗАДАЧА",-30} | ");
            if (showDone) Console.Write($"{"СТАТУС",-12} | ");
            if (showDate) Console.Write($"{"ДАТА",-16} | ");
            Console.WriteLine("\n" + new string('-', 70));

            for (int i = 0; i < count; i++)
            {
                if (showIndex) Console.Write($"{i,-5} | ");
                
                string shortText = items[i].Text.Replace("\n", " ");
                if (shortText.Length > 30) shortText = shortText.Substring(0, 27) + "...";
                Console.Write($"{shortText,-30} | ");

                if (showDone) Console.Write($"{(items[i].IsDone ? "сделано" : "не сделано"),-12} | ");
                if (showDate) Console.Write($"{items[i].LastUpdate:dd.MM.yyyy HH:mm,-16} | ");
                
                Console.WriteLine();
            }
        }

        private TodoItem[] IncreaseArray(TodoItem[] oldItems, TodoItem newItem)
        {
            TodoItem[] newItems = new TodoItem[oldItems.Length * 2];
            Array.Copy(oldItems, newItems, oldItems.Length);
            newItems[oldItems.Length] = newItem; 
            return newItems;
        }

    }
    
}