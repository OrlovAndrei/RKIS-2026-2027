using System;

namespace TodoListApp
{
    public class TodoItem
    {
        private const int MaxPreviewLength = 30;
        private string _text;
        private bool _isDone;
        private DateTime _lastUpdate;

        public string Text
        {
            get { return _text; }
            private set { _text = value; }
        }

        public bool IsDone
        {
            get { return _isDone; }
            private set { _isDone = value; }
        }

        public DateTime LastUpdate
        {
            get { return _lastUpdate; }
            private set { _lastUpdate = value; }
        }

        public TodoItem(string text)
        {
            _text = text;
            _isDone = false;
            _lastUpdate = DateTime.Now;
        }

        public TodoItem(string text, bool isDone, DateTime lastUpdate)
        {
            _text = text;
            _isDone = isDone;
            _lastUpdate = lastUpdate;
        }

        public void MarkDone()
        {
            _isDone = true;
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
            string status = _isDone ? "выполнена" : "не выполнена";
            return $"{preview} | {status} | {_lastUpdate:yyyy-MM-dd HH:mm:ss}";
        }

        public string GetFullInfo()
        {
            string status = _isDone ? "выполнена" : "не выполнена";
            return $"Текст:\n{_text}\nСтатус: {status}\nДата изменения: {_lastUpdate}";
        }
    }
}
