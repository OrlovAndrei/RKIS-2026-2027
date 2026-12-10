using System;
using System.Globalization;
using System.Text;

namespace TodoList
{
    internal class TodoList
    {
        private const int InitialCapacity = 2;
        private const int GrowthFactor = 2;
        private const string DateFormat = "dd.MM.yyyy HH:mm";
        private const int MaxPreviewLength = 30;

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
            if (item is null)
            {
                return;
            }

            if (_count >= _items.Length)
            {
                _items = IncreaseArray(_items, item);
            }
            else
            {
                _items[_count] = item;
            }

            _count++;
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= _count)
            {
                return false;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            _items[_count] = null!;
            return true;
        }

        public TodoItem? GetItem(int index)
        {
            if (index < 0 || index >= _count)
            {
                return null;
            }

            return _items[index];
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (_count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            string[] indexCol = new string[_count];
            string[] taskCol = new string[_count];
            string[] statusCol = new string[_count];
            string[] dateCol = new string[_count];
            int visibleRows = 0;

            int maxIdxWidth = "Index".Length;
            int maxTaskWidth = "Task".Length;
            int maxStatusWidth = "Status".Length;
            int maxDateWidth = "Date".Length;

            for (int i = 0; i < _count; i++)
            {
                TodoItem? current = _items[i];
                if (current is null)
                {
                    continue;
                }

                string idxText = i.ToString(CultureInfo.InvariantCulture);
                string singleLineText = (current.Text ?? string.Empty).Replace("\r\n", " ").Replace("\n", " ");
                string taskText = singleLineText.Length > MaxPreviewLength
                    ? singleLineText.Substring(0, MaxPreviewLength) + "..."
                    : singleLineText;
                string statusText = current.IsDone ? "выполнена" : "не выполнена";
                string dateText = current.LastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);

                indexCol[visibleRows] = idxText;
                taskCol[visibleRows] = taskText;
                statusCol[visibleRows] = statusText;
                dateCol[visibleRows] = dateText;
                visibleRows++;

                if (showIndex && idxText.Length > maxIdxWidth) maxIdxWidth = idxText.Length;
                if (taskText.Length > maxTaskWidth) maxTaskWidth = taskText.Length;
                if (showDone && statusText.Length > maxStatusWidth) maxStatusWidth = statusText.Length;
                if (showDate && dateText.Length > maxDateWidth) maxDateWidth = dateText.Length;
            }

            if (visibleRows == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            PrintHeader(showIndex, showDone, showDate, maxIdxWidth, maxTaskWidth, maxStatusWidth, maxDateWidth);
            PrintSeparator(showIndex, showDone, showDate, maxIdxWidth, maxTaskWidth, maxStatusWidth, maxDateWidth);

            for (int r = 0; r < visibleRows; r++)
            {
                PrintRow(
                    showIndex,
                    showDone,
                    showDate,
                    indexCol[r],
                    taskCol[r],
                    statusCol[r],
                    dateCol[r],
                    maxIdxWidth,
                    maxTaskWidth,
                    maxStatusWidth,
                    maxDateWidth
                );
            }
        }

        private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
        {
            int currentLength = items.Length;
            int newLength = currentLength == 0 ? InitialCapacity : currentLength * GrowthFactor;
            TodoItem[] resized = new TodoItem[newLength];

            for (int i = 0; i < _count; i++)
            {
                resized[i] = items[i];
            }

            resized[_count] = item;
            return resized;
        }

        private static void PrintHeader(
            bool showIndex,
            bool showDone,
            bool showDate,
            int idxW,
            int taskW,
            int statusW,
            int dateW)
        {
            var sb = new StringBuilder();
            if (showIndex) sb.Append($"| {"Index".PadRight(idxW)} ");
            sb.Append($"| {"Task".PadRight(taskW)} ");
            if (showDone) sb.Append($"| {"Status".PadRight(statusW)} ");
            if (showDate) sb.Append($"| {"Date".PadRight(dateW)} ");
            sb.Append('|');
            Console.WriteLine(sb.ToString());
        }

        private static void PrintSeparator(
            bool showIndex,
            bool showDone,
            bool showDate,
            int idxW,
            int taskW,
            int statusW,
            int dateW)
        {
            var sb = new StringBuilder();
            if (showIndex) sb.Append($"|-{new string('-', idxW)}-");
            sb.Append($"|-{new string('-', taskW)}-");
            if (showDone) sb.Append($"|-{new string('-', statusW)}-");
            if (showDate) sb.Append($"|-{new string('-', dateW)}-");
            sb.Append('|');
            Console.WriteLine(sb.ToString());
        }

        private static void PrintRow(
            bool showIndex,
            bool showDone,
            bool showDate,
            string idx,
            string task,
            string status,
            string date,
            int idxW,
            int taskW,
            int statusW,
            int dateW)
        {
            var sb = new StringBuilder();
            if (showIndex) sb.Append($"| {idx.PadRight(idxW)} ");
            sb.Append($"| {task.PadRight(taskW)} ");
            if (showDone) sb.Append($"| {status.PadRight(statusW)} ");
            if (showDate) sb.Append($"| {date.PadRight(dateW)} ");
            sb.Append('|');
            Console.WriteLine(sb.ToString());
        }
    }
}