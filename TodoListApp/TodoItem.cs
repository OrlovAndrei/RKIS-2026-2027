using System;

namespace TodoListApp
{
    public enum TodoStatus
    {
        NotStarted,   // не начато
        InProgress,   // в процессе
        Completed,    // выполнено
        Postponed,    // отложено
        Failed        // провалено
    }

    internal class TodoItem
    {
        private string _text;
        private TodoStatus _isDone;
        private DateTime _lastUpdate;

        public string Text
        {
            get { return _text; }
            private set { _text = value; }
        }

        public TodoStatus IsDone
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
            this._text = text;
            this._isDone = TodoStatus.NotStarted;
            this._lastUpdate = DateTime.Now;
        }

        public void SetStatus(TodoStatus newStatus)
        {
            _isDone = newStatus;
            _lastUpdate = DateTime.Now;
        }
        public void MarkDone()
        {
            SetStatus(TodoStatus.Completed);
        }

        public void UpdateText(string newText)
        {
            _text = newText;
            _lastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            string shortText = _text.Replace("\n", " ").Replace("\r", " ");
            if (shortText.Length > 30 )
            {
                shortText = shortText.Substring(0, 27) + "...";
            }
            return $"{shortText}";
        }

        public string GetFullInfo()
        {
            return $"Текст: {_text}\nСтатус: {_isDone}\nДата изменения: {_lastUpdate:dd.MM.yyyy HH.mm}";
        }

        public void RestoreState(TodoStatus isDone, DateTime lastUpdate)
        {
            _isDone = isDone;
            _lastUpdate = lastUpdate;
        }
    }
}
