using System;

namespace TodoListApp
{
    public enum TodoStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Postponed,
        Failed
    }

    public class TodoItem
    {
        private string _text;
        private TodoStatus _status;
        private DateTime _lastUpdate;

        public string Text { get => _text; private set => _text = value; }
        public TodoStatus Status { get => _status; private set => _status = value; }
        public DateTime LastUpdate { get => _lastUpdate; private set => _lastUpdate = value; }

        public TodoItem(string text)
        {
            _text = text;
            _status = TodoStatus.NotStarted;
            _lastUpdate = DateTime.Now;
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
            string shortText = _text.Replace("\r", " ").Replace("\n", " ");
            if (shortText.Length > 30) shortText = shortText.Substring(0, 27) + "...";
            return $"{shortText} [{_status}] {_lastUpdate:dd.MM.yyyy}";
        }

        public string GetFullInfo()
        {
            return $"Текст:\n{_text}\nСтатус: {_status}\nДата изменения: {_lastUpdate:dd.MM.yyyy HH:mm}";
        }
    }
}