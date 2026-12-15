using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> _items;
        public int Count => _items.Count;

        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count)
                    throw new ArgumentOutOfRangeException();
                return _items[index];
            }
        }

        public void Add(TodoItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return false;
            }
            _items.RemoveAt(index);
            return true;
        }

        public bool SetStatus(int index, TodoStatus status)
        {
            if (index >= 0 && index < _items.Count)
            {
                _items[index].SetStatus(status);
                return true;
            }
            return false;
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }
            string header = "";
            if (showIndex) header += $"{"Индекс",-8} | ";
            if (showStatus) header += $"{"Статус",-14} | ";
            if (showDate) header += $"{"Дата изменения",-18} | ";
            header += $"{"Задачи",-34}";
            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));
            int index = 1;
            foreach (TodoItem current in _items)
            {
                string row = "";
                if (showIndex)
                    row += $"{index,-8} | ";
                if (showStatus)
                    row += $"{current.Status,-14} | ";
                if (showDate)
                    row += $"{current.LastUpdate,-18:dd.MM.yyyy HH:mm} | ";
                string taskText = current.Text.Replace("\n", " ");
                if (taskText.Length > 30)
                {
                    taskText = taskText.Substring(0, 30) + "...";
                }
                row += $"{taskText,-34}";
                Console.WriteLine(row);
                index++;
            }
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
