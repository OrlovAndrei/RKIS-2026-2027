using System;
using System.Text;

namespace TodoListApp
{
    public class TodoList
    {
        private const int InitialCapacity = 2;

        private TodoItem[] _items;
        private int _count;

        public int Count => _count;

        public TodoList()
        {
            _items = new TodoItem[InitialCapacity];
            _count = 0;
        }

        public void Add(TodoItem item)
        {
            if (item == null)
                return;

            if (_count == _items.Length)
            {
                IncreaseArray(_items, item);
                return;
            }

            _items[_count++] = item;
        }

        public bool Delete(int index)
        {
            if (index < 1 || index > _count)
                return false;

            int arrayIndex = index - 1;
            for (int i = arrayIndex; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _items[_count - 1] = null;
            _count--;
            return true;
        }

        public TodoItem GetItem(int index)
        {
            if (index < 1 || index > _count)
                return null;

            return _items[index - 1];
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (_count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            string[] previews = new string[_count];
            int taskColWidth = "Задача".Length;
            for (int i = 0; i < _count; i++)
            {
                previews[i] = _items[i].GetShortText();
                if (previews[i].Length > taskColWidth)
                    taskColWidth = previews[i].Length;
            }

            int indexColWidth = Math.Max("Индекс".Length, _count.ToString().Length);
            int statusColWidth = "не выполнена".Length;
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

            for (int i = 0; i < _count; i++)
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

        private void IncreaseArray(TodoItem[] items, TodoItem item)
        {
            TodoItem[] newItems = new TodoItem[items.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                newItems[i] = items[i];
            }

            newItems[_count++] = item;
            _items = newItems;
        }
    }
}

