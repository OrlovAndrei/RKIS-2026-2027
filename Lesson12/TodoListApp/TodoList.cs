using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private const int MaxPreviewLength = 30;
        private List<TodoItem> _items;

        public event Action<TodoItem>? OnTodoAdded;
        public event Action<TodoItem>? OnTodoDeleted;
        public event Action<TodoItem>? OnTodoUpdated;
        public event Action<TodoItem>? OnStatusChanged;

        public int Count
        {
            get { return _items.Count; }
        }

        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count) return null;
                return _items[index];
            }
        }

        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            foreach (TodoItem item in _items)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(TodoItem item)
        {
            _items.Add(item);
            OnTodoAdded?.Invoke(item);
        }

        public void Insert(int index, TodoItem item)
        {
            if (index < 0) index = 0;
            if (index > _items.Count) index = _items.Count;
            _items.Insert(index, item);
            OnTodoAdded?.Invoke(item);
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            TodoItem removed = _items[index];
            _items.RemoveAt(index);
            OnTodoDeleted?.Invoke(removed);
        }

        public TodoItem GetItem(int index)
        {
            return this[index];
        }

        public void SetStatus(int index, TodoStatus status)
        {
            TodoItem item = this[index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            item.SetStatus(status);
            OnStatusChanged?.Invoke(item);
        }

        public void Update(int index, string newText)
        {
            TodoItem item = this[index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            item.UpdateText(newText);
            OnTodoUpdated?.Invoke(item);
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            StringBuilder header = new StringBuilder("|");
            StringBuilder line = new StringBuilder("+");
            if (showIndex)
            {
                header.Append($" {"Индекс",-6} |");
                line.Append("--------+");
            }
            header.Append($" {"Задача",-33} |");
            line.Append("-----------------------------------+");
            if (showStatus)
            {
                header.Append($" {"Статус",-13} |");
                line.Append("---------------+");
            }
            if (showDate)
            {
                header.Append($" {"Дата изменения",-19} |");
                line.Append("---------------------+");
            }

            Console.WriteLine(line.ToString());
            Console.WriteLine(header.ToString());
            Console.WriteLine(line.ToString());

            int i = 0;
            foreach (TodoItem item in this)
            {
                string clean = (item.Text ?? "").Replace("\r", "").Replace("\n", " ");
                string preview = clean.Length > MaxPreviewLength ? clean.Substring(0, MaxPreviewLength) + "..." : clean;

                StringBuilder row = new StringBuilder("|");
                if (showIndex)
                {
                    row.Append($" {i,-6} |");
                }
                row.Append($" {preview,-33} |");
                if (showStatus)
                {
                    row.Append($" {item.Status,-13} |");
                }
                if (showDate)
                {
                    row.Append($" {item.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss"),-19} |");
                }
                Console.WriteLine(row.ToString());
                i++;
            }

            Console.WriteLine(line.ToString());
        }
    }
}
