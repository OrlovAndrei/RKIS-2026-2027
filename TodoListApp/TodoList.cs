using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList
    {
        private List<TodoItem> _items;

        public int Count => _items.Count;

        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        // Индексатор для доступа к задаче по индексу
        public TodoItem this[int index]
        {
            get
            {
                if (index < 0  index >= _items.Count)
                    return null;

                return _items[index];
            }
        }

        public void Add(TodoItem item)
        {
            if (item == null)
                return;

            _items.Add(item);
        }

        public void Delete(int index)
        {
            if (index < 0  index >= _items.Count)
                return;

            _items.RemoveAt(index);
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0  index >= _items.Count)
                return null;

            return _items[index];
        }

        // Изменение статуса задачи
        public void SetStatus(int index, TodoStatus status)
        {
            if (index < 0  index >= _items.Count)
                return;

            _items[index].SetStatus(status);
        }

        // Итератор с использованием yield return
        public IEnumerable<TodoItem> GetItems()
        {
            foreach (TodoItem item in _items)
            {
                yield return item;
            }
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            Console.WriteLine("\n--- Список задач ---");

            for (int i = 0; i < _items.Count; i++)
            {
                TodoItem item = _items[i];

                string line = "";

                if (showIndex)
                    line += $"[{i + 1}] ";

                string rawText = item.Text.Replace("\n", " ");
                string shortText = rawText.Length > 30
                    ? rawText.Substring(0, 27) + "..."
                    : rawText;

                line += $"Задача: {shortText}";

                if (showStatus)
                    line += $" | Статус: {item.Status}";

                if (showDate)
                    line += $" | Дата: {item.LastUpdate:dd.MM.yyyy HH:mm}";

                Console.WriteLine(line);
            }

            Console.WriteLine("--------------------");
        }
    }
}