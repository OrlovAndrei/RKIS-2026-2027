using System;
using System.Text;

namespace TodoListApp
{
    public class TodoList
    {
        private const int InitialCapacity = 2;
        private const int ResizeMultiplier = 2;
        private const int MaxPreviewLength = 30;

        private TodoItem[] _items;
        private int _count;
        public string FilePath { get; set; }

        public int Count
        {
            get { return _count; }
        }

        public TodoList()
        {
            _items = new TodoItem[InitialCapacity];
            _count = 0;
        }

        public void Add(TodoItem item)
        {
            if (_count >= _items.Length)
            {
                _items = IncreaseArray(_items, item);
            }
            else
            {
                _items[_count] = item;
            }
            _count++;
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(this, FilePath);
            }
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _count)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _count--;
            _items[_count] = null;
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(this, FilePath);
            }
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _count)
            {
                return null;
            }
            return _items[index];
        }

        public void Done(int index)
        {
            TodoItem item = GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            item.MarkDone();
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(this, FilePath);
            }
        }

        public void Update(int index, string newText)
        {
            TodoItem item = GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            item.UpdateText(newText);
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(this, FilePath);
            }
        }

        public void View(bool showIndex, bool showDone, bool showDate)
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
            if (showDone)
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

            for (int i = 0; i < _count; i++)
            {
                TodoItem item = _items[i];
                string clean = (item.Text ?? "").Replace("\r", "").Replace("\n", " ");
                string preview = clean.Length > MaxPreviewLength ? clean.Substring(0, MaxPreviewLength) + "..." : clean;

                StringBuilder row = new StringBuilder("|");
                if (showIndex)
                {
                    row.Append($" {i,-6} |");
                }
                row.Append($" {preview,-33} |");
                if (showDone)
                {
                    string st = item.IsDone ? "выполнена" : "не выполнена";
                    row.Append($" {st,-13} |");
                }
                if (showDate)
                {
                    row.Append($" {item.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss"),-19} |");
                }
                Console.WriteLine(row.ToString());
            }

            Console.WriteLine(line.ToString());
        }

        private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
        {
            TodoItem[] newItems = new TodoItem[items.Length * ResizeMultiplier];
            for (int i = 0; i < items.Length; i++)
            {
                newItems[i] = items[i];
            }
            newItems[_count] = item;
            return newItems;
        }
    }
}
