using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    internal class TodoList : IEnumerable<TodoItem>
    {
        private const int MaxTextLength = 30;
        private const string TextTruncationSuffix = "...";
        private const char NewLineChar = '\n';
        private const string IndexHeader = "Индекс";
        private const string TextHeader = "Задача";
        private const string StatusHeader = "Статус";
        private const string DateHeader = "Дата изменения";
        private const string ColumnSeparator = " | ";

        private List<TodoItem> _items = new List<TodoItem>();

        // Количество задач в списке
        public int Count
        {
            get { return _items.Count; }
        }

        // Индексатор: доступ к задаче по индексу
        public TodoItem this[int index]
        {
            get { return _items[index]; }
        }

        // Добавляет задачу в список
        public void Add(TodoItem item)
        {
            _items.Add(item);
        }

        // Удаляет задачу по индексу
        public void Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
                return;

            _items.RemoveAt(index);
        }

        // Изменяет статус задачи по индексу
        public void SetStatus(int index, TodoStatus status)
        {
            if (index < 0 || index >= _items.Count)
                return;

            _items[index].SetStatus(status);
        }

        // Выводит задачи в виде таблицы, набор колонок зависит от флагов
        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            // строки таблицы: первая — заголовки
            string[][] rows = new string[_items.Count + 1][];
            rows[0] = new string[] { IndexHeader, TextHeader, StatusHeader, DateHeader };

            for (int i = 0; i < _items.Count; i++)
            {
                string statusText = _items[i].Status.ToString();
                rows[i + 1] = new string[] { i.ToString(), ShortenText(_items[i].Text), statusText, _items[i].LastUpdate.ToString() };
            }

            // какие колонки показывать: индекс, текст, статус, дата
            bool[] visibleColumns = { showIndex, true, showStatus, showDate };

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

        // Итератор: позволяет перебирать задачи через foreach
        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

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
