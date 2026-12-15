using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> _items = new();

        public event Action<TodoItem>? OnTodoAdded;
        public event Action<TodoItem>? OnTodoDeleted;
        public event Action<TodoItem>? OnTodoUpdated;
        public event Action<TodoItem>? OnStatusChanged;

        public int Count => _items.Count;

        public TodoItem this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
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

        public bool Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return false;
            }
            var deletedItem = _items[index];
            _items.RemoveAt(index);
            OnTodoDeleted?.Invoke(deletedItem);
            return true;
        }

        public TodoItem? GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return null;
            }
            return _items[index];
        }

        public bool Update(int index, string newText)
        {
            if (index < 0 || index >= _items.Count)
            {
                return false;
            }
            _items[index].UpdateText(newText);
            OnTodoUpdated?.Invoke(_items[index]);
            return true;
        }

        public bool SetStatus(int index, TodoStatus status)
        {
            if (index < 0 || index >= _items.Count)
            {
                return false;
            }
            _items[index].SetStatus(status);
            OnStatusChanged?.Invoke(_items[index]);
            return true;
        }

        public void View(bool showIndex = false, bool showStatus = false, bool showDate = false, TodoStatus? statusFilter = null)
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            var rows = new List<string[]>();
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                if (statusFilter.HasValue && item.Status != statusFilter.Value)
                {
                    continue;
                }

                var columns = new List<string>();
                if (showIndex)
                {
                    columns.Add($"[{i}]");
                }

                string preview = item.Text.Replace("\n", " ");
                if (preview.Length > 30)
                {
                    preview = preview.Substring(0, 30) + "...";
                }
                columns.Add($"\"{preview}\"");

                if (showStatus)
                {
                    columns.Add($"[{item.Status}]");
                }

                if (showDate)
                {
                    columns.Add(item.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss"));
                }

                rows.Add(columns.ToArray());
            }

            if (rows.Count == 0) return;
            int[] widths = new int[rows[0].Length];
            foreach (var row in rows)
                for (int column = 0; column < row.Length; column++)
                    widths[column] = Math.Max(widths[column], row[column].Length);
            foreach (var row in rows)
            {
                var sb = new StringBuilder();
                for (int column = 0; column < row.Length; column++)
                {
                    sb.Append(column == row.Length - 1 ? row[column] : row[column].PadRight(widths[column] + 2));
                }
                Console.WriteLine(sb);
            }
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
