using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private readonly List<TodoItem> _items;

        public event Action<TodoItem> OnTodoAdded;
        public event Action<TodoItem> OnTodoDeleted;
        public event Action<TodoItem> OnTodoUpdated;
        public event Action<TodoItem> OnStatusChanged;

        public int Count => _items.Count;

        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        public TodoList(List<TodoItem> items)
        {
            _items = items ?? new List<TodoItem>();
        }

        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return _items[index];
            }
        }

        public void Add(TodoItem item)
        {
            if (item == null)
                return;

            _items.Add(item);
            OnTodoAdded?.Invoke(item);
        }

        public bool Insert(int index, TodoItem item)
        {
            if (item == null || index < 1 || index > _items.Count + 1)
                return false;

            _items.Insert(index - 1, item);
            OnTodoAdded?.Invoke(item);
            return true;
        }

        public bool Remove(TodoItem item)
        {
            if (item == null)
                return false;

            if (_items.Remove(item))
            {
                OnTodoDeleted?.Invoke(item);
                return true;
            }

            return false;
        }

        public bool Delete(int index)
        {
            if (index < 1 || index > _items.Count)
                return false;

            TodoItem item = _items[index - 1];
            _items.RemoveAt(index - 1);
            OnTodoDeleted?.Invoke(item);
            return true;
        }

        public bool Update(int index, string newText)
        {
            if (index < 1 || index > _items.Count)
                return false;

            TodoItem item = _items[index - 1];
            item.UpdateText(newText);
            OnTodoUpdated?.Invoke(item);
            return true;
        }

        public bool SetStatus(int index, TodoStatus status)
        {
            if (index < 1 || index > _items.Count)
                return false;

            TodoItem item = _items[index - 1];
            item.SetStatus(status);
            OnStatusChanged?.Invoke(item);
            return true;
        }

        public TodoItem GetItem(int index)
        {
            if (index < 1 || index > _items.Count)
                return null;

            return _items[index - 1];
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            string[] previews = new string[_items.Count];
            int taskColWidth = "Задача".Length;
            int statusColWidth = "Статус".Length;

            for (int i = 0; i < _items.Count; i++)
            {
                previews[i] = _items[i].GetShortText();
                if (previews[i].Length > taskColWidth)
                    taskColWidth = previews[i].Length;

                int statusLen = _items[i].GetStatusText().Length;
                if (statusLen > statusColWidth)
                    statusColWidth = statusLen;
            }

            int indexColWidth = Math.Max("Индекс".Length, _items.Count.ToString().Length);
            int dateColWidth = Math.Max("Дата изменения".Length, TodoItem.DateFormat.Length);

            var header = new StringBuilder("|");
            var separator = new StringBuilder("|");

            if (showIndex)
            {
                header.Append($" {"Индекс".PadRight(indexColWidth)} |");
                separator.Append(new string('-', indexColWidth + 2)).Append('|');
            }

            header.Append($" {"Задача".PadRight(taskColWidth)} |");
            separator.Append(new string('-', taskColWidth + 2)).Append('|');

            if (showDone)
            {
                header.Append($" {"Статус".PadRight(statusColWidth)} |");
                separator.Append(new string('-', statusColWidth + 2)).Append('|');
            }

            if (showDate)
            {
                header.Append($" {"Дата изменения".PadRight(dateColWidth)} |");
                separator.Append(new string('-', dateColWidth + 2)).Append('|');
            }

            Console.WriteLine(header.ToString());
            Console.WriteLine(separator.ToString());

            for (int i = 0; i < _items.Count; i++)
            {
                var row = new StringBuilder("|");
                if (showIndex)
                {
                    row.Append($" {(i + 1).ToString().PadRight(indexColWidth)} |");
                }

                row.Append($" {previews[i].PadRight(taskColWidth)} |");

                if (showDone)
                {
                    row.Append($" {_items[i].GetStatusText().PadRight(statusColWidth)} |");
                }

                if (showDate)
                {
                    row.Append($" {_items[i].LastUpdate.ToString(TodoItem.DateFormat).PadRight(dateColWidth)} |");
                }

                Console.WriteLine(row.ToString());
            }
        }
    }
}
