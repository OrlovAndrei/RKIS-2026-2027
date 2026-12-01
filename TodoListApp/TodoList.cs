using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private const int TextWidth = 33;
        private const int StatusWidth = 11;

        private readonly List<TodoItem> items = new List<TodoItem>();

        public event Action<TodoItem> OnTodoAdded;
        public event Action<TodoItem> OnTodoDeleted;
        public event Action<TodoItem> OnTodoUpdated;
        public event Action<TodoItem> OnStatusChanged;

        public int Count => items.Count;

        /// <summary>Доступ к задаче по индексу. Для неверного индекса возвращается null.</summary>
        public TodoItem this[int index] => IsValidIndex(index) ? items[index] : null;

        public void Add(TodoItem item)
        {
            if (item == null)
            {
                return;
            }

            items.Add(item);
            OnTodoAdded?.Invoke(item);
        }

        public void Delete(int index)
        {
            if (!IsValidIndex(index))
            {
                return;
            }

            TodoItem removedItem = items[index];
            items.RemoveAt(index);
            OnTodoDeleted?.Invoke(removedItem);
        }

        public TodoItem GetItem(int index)
        {
            return this[index];
        }

        public void SetStatus(int index, TodoStatus status)
        {
            if (!IsValidIndex(index))
            {
                return;
            }

            items[index].SetStatus(status);
            OnStatusChanged?.Invoke(items[index]);
        }

        public void Update(int index, string newText)
        {
            if (!IsValidIndex(index))
            {
                return;
            }

            items[index].UpdateText(newText);
            OnTodoUpdated?.Invoke(items[index]);
        }

        /// <summary>Снимок задач для отмены изменений.</summary>
        public List<TodoItem> CreateSnapshot()
        {
            List<TodoItem> snapshot = new List<TodoItem>();
            foreach (TodoItem item in items)
            {
                snapshot.Add(item.Clone());
            }

            return snapshot;
        }

        /// <summary>Восстанавливает состояние из снимка.</summary>
        public void RestoreSnapshot(List<TodoItem> snapshot)
        {
            items.Clear();

            if (snapshot == null)
            {
                return;
            }

            foreach (TodoItem item in snapshot)
            {
                items.Add(item.Clone());
            }
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            int indexWidth = Math.Max(2, (items.Count - 1).ToString().Length);

            if (showIndex || showStatus || showDate)
            {
                List<string> header = new List<string>();
                if (showIndex) header.Add("№".PadRight(indexWidth));
                header.Add("Задача".PadRight(TextWidth));
                if (showStatus) header.Add("Статус".PadRight(StatusWidth));
                if (showDate) header.Add("Изменено");
                Console.WriteLine(string.Join(" | ", header));
            }

            for (int i = 0; i < items.Count; i++)
            {
                List<string> columns = new List<string>();

                if (showIndex)
                {
                    columns.Add(i.ToString().PadRight(indexWidth));
                }

                columns.Add(FormatShortText(items[i].Text).PadRight(TextWidth));

                if (showStatus)
                {
                    columns.Add(TodoItem.GetStatusText(items[i].Status).PadRight(StatusWidth));
                }

                if (showDate)
                {
                    columns.Add(items[i].LastUpdate.ToString("dd.MM.yyyy HH:mm"));
                }

                Console.WriteLine(string.Join(" | ", columns).TrimEnd());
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

        private bool IsValidIndex(int index)
        {
            return index >= 0 && index < items.Count;
        }

        private static string FormatShortText(string text)
        {
            string singleLine = text.Replace("\r", " ").Replace("\n", " ");
            return singleLine.Length > 30 ? singleLine.Substring(0, 30) + "..." : singleLine;
        }
    }
}