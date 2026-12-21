using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private readonly List<TodoItem> items = new List<TodoItem>();

        public int Count => items.Count;

        // Индексатор
        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Count)
                    throw new IndexOutOfRangeException("Неверный индекс задачи.");
                return items[index];
            }
            set
            {
                if (index < 0 || index >= items.Count)
                    throw new IndexOutOfRangeException("Неверный индекс задачи.");
                items[index] = value;
            }
        }

        public void Add(TodoItem item)
        {
            if (item != null) items.Add(item);
        }

        public void Delete(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                items.RemoveAt(index);
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс.");
            }
        }

        public void SetStatus(int index, TodoStatus status)
        {
            if (index >= 0 && index < items.Count)
            {
                items[index].SetStatus(status);
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс.");
            }
        }

        public TodoItem GetItem(int index)
        {
            if (index >= 0 && index < items.Count)
                return items[index];
            return null;
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            if (showIndex) Console.Write($"{"IDX",-5} | ");
            Console.Write($"{"ЗАДАЧА",-30} | ");
            if (showStatus) Console.Write($"{"СТАТУС",-15} | ");
            if (showDate) Console.Write($"{"ДАТА",-16} | ");
            Console.WriteLine("\n" + new string('-', 75));

            int idx = 0;
            foreach (TodoItem item in items)
            {
                if (showIndex) Console.Write($"{idx,-5} | ");

                string shortText = item.Text.Replace("\n", " ");
                if (shortText.Length > 30) shortText = shortText.Substring(0, 27) + "...";
                Console.Write($"{shortText,-30} | ");

                if (showStatus) Console.Write($"{item.GetStatusText(),-15} | ");
                if (showDate) Console.Write($"{item.LastUpdate:dd.MM.yyyy HH:mm,-16} | ");
                Console.WriteLine();
                idx++;
            }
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


    }


}