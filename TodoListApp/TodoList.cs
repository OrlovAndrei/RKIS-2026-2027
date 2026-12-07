using System;

namespace TodoListApp
{
    internal class TodoList
    {
        private const int InitialCapacity = 2;
        private const int GrowthFactor = 2;
        private const int MaxTextLength = 30;
        private const string TextTruncationSuffix = "...";
        private const char NewLineChar = '\n';
        private const string StatusDoneText = "сделано";
        private const string StatusNotDoneText = "не сделано";
        private const string IndexHeader = "Индекс";
        private const string TextHeader = "Задача";
        private const string StatusHeader = "Статус";
        private const string DateHeader = "Дата изменения";
        private const string ColumnSeparator = " | ";

        private TodoItem[] _items = new TodoItem[InitialCapacity];
        private int _count = 0;

        // Количество задач в списке
        public int Count
        {
            get { return _count; }
        }

        // Добавляет задачу в список
        public void Add(TodoItem item)
        {
            if (_count == _items.Length)
            {
                IncreaseArray(_items, item);
                return;
            }

            _items[_count] = item;
            _count++;
        }

        // Удаляет задачу по индексу, элементы после неё сдвигаются влево
        public void Delete(int index)
        {
            if (index < 0 || index >= _count)
                return;

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            _items[_count] = null;
        }

        // Возвращает задачу по индексу или null, если такой задачи нет
        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _count)
                return null;

            return _items[index];
        }

        // Выводит задачи в виде таблицы, набор колонок зависит от флагов
        public void View(bool showIndex, bool showDone, bool showDate)
        {
            // строки таблицы: первая — заголовки
            string[][] rows = new string[_count + 1][];
            rows[0] = new string[] { IndexHeader, TextHeader, StatusHeader, DateHeader };

            for (int i = 0; i < _count; i++)
            {
                string statusText = _items[i].IsDone ? StatusDoneText : StatusNotDoneText;
                rows[i + 1] = new string[] { i.ToString(), ShortenText(_items[i].Text), statusText, _items[i].LastUpdate.ToString() };
            }

            // какие колонки показывать: индекс, текст, статус, дата
            bool[] visibleColumns = { showIndex, true, showDone, showDate };

            // ширина каждой колонки — по самой длинной ячейке
            int[] widths = new int[visibleColumns.Length];
            foreach (string[] row in rows)
            {
                for (int column = 0; column < row.Length; column++)
                    widths[column] = Math.Max(widths[column], row[column].Length);
            }

            foreach (string[] row in rows)
            {
                string line = "";

                for (int column = 0; column < row.Length; column++)
                {
                    if (!visibleColumns[column])
                        continue;

                    if (line != "")
                        line += ColumnSeparator;

                    line += row[column].PadRight(widths[column]);
                }

                Console.WriteLine(line);
            }
        }

        // Увеличивает массив при переполнении и добавляет в него новую задачу
        private void IncreaseArray(TodoItem[] items, TodoItem item)
        {
            TodoItem[] newItems = new TodoItem[items.Length * GrowthFactor];

            for (int i = 0; i < items.Length; i++)
            {
                newItems[i] = items[i];
            }

            newItems[_count] = item;
            _count++;
            _items = newItems;
        }

        // Заменяет переводы строк пробелами и обрезает текст до MaxTextLength символов
        private static string ShortenText(string text)
        {
            if (text == null)
                return "";

            string singleLine = text.Replace(NewLineChar, ' ');
            if (singleLine.Length > MaxTextLength)
                return singleLine.Substring(0, MaxTextLength) + TextTruncationSuffix;

            return singleLine;
        }
    }
}
