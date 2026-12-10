using System;
using System.Globalization;

namespace TodoList
{
    internal class TodoItem
    {
        private const string DateFormat = "dd.MM.yyyy HH:mm";
        private const int MaxShortTextLength = 30;

        private string _text;
        private bool _isDone;
        private DateTime _lastUpdate;

        public string Text
        {
            get => _text;
            private set => _text = value;
        }

        public bool IsDone
        {
            get => _isDone;
            private set => _isDone = value;
        }

        public DateTime LastUpdate
        {
            get => _lastUpdate;
            private set => _lastUpdate = value;
        }

        public TodoItem(string text)
        {
            _text = text ?? string.Empty;
            _isDone = false;
            _lastUpdate = DateTime.Now;
        }

        public void MarkDone()
        {
            _isDone = true;
            _lastUpdate = DateTime.Now;
        }

        public void UpdateText(string newText)
        {
            _text = newText ?? string.Empty;
            _lastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            string singleLine = (_text ?? string.Empty).Replace("\r\n", " ").Replace("\n", " ");
            string shortText = singleLine.Length > MaxShortTextLength
                ? singleLine.Substring(0, MaxShortTextLength) + "..."
                : singleLine;

            string status = _isDone ? "выполнена" : "не выполнена";
            string date = _lastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);

            return $"{shortText} | {status} | {date}";
        }

        public string GetFullInfo()
        {
            string status = _isDone ? "выполнена" : "не выполнена";
            string date = _lastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);

            return $"Статус: {status}\nДата последнего изменения: {date}\nТекст задачи:\n{_text}";
        }
    }
}
