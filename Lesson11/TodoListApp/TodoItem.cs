using System;

namespace TodoListApp
{
    public class TodoItem
    {
        private const int MaxPreviewLength = 30;
        private string _text;
        private TodoStatus _status;
        private DateTime _lastUpdate;

        public string Text
        {
            get { return _text; }
            private set { _text = value; }
        }

        public TodoStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public DateTime LastUpdate
        {
            get { return _lastUpdate; }
            private set { _lastUpdate = value; }
        }

        public TodoItem(string text)
        {
            _text = text;
            _status = TodoStatus.NotStarted;
            _lastUpdate = DateTime.Now;
        }

        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            _text = text;
            _status = status;
            _lastUpdate = lastUpdate;
        }

        public void SetStatus(TodoStatus status)
        {
            _status = status;
            _lastUpdate = DateTime.Now;
        }

        public void UpdateText(string newText)
        {
            _text = newText;
            _lastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            string clean = (_text ?? "").Replace("\r", "").Replace("\n", " ");
            string preview = clean.Length > MaxPreviewLength ? clean.Substring(0, MaxPreviewLength) + "..." : clean;
            return $"{preview} | {_status} | {_lastUpdate:yyyy-MM-dd HH:mm:ss}";
        }

        public string GetFullInfo()
        {
            return $"Текст:\n{_text}\nСтатус: {_status}\nДата изменения: {_lastUpdate}";
        }
    }
}
