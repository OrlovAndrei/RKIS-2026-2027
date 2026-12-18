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
        private string text;
        private TodoStatus status;
        private DateTime lastUpdate;

        public string Text { get => text; private set => text = value; }
        public TodoStatus Status { get => status; private set => status = value; }
        public DateTime LastUpdate { get => lastUpdate; private set => lastUpdate = value; }

        public TodoItem(string text)
        {
            text = text;
            status = TodoStatus.NotStarted;
            lastUpdate = DateTime.Now;
        }

        public void SetStatus(TodoStatus status)
        {
            status = status;
            lastUpdate = DateTime.Now;
        }

        public void UpdateText(string newText)
        {
            text = newText;
            lastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            string shortText = text.Replace("\r", " ").Replace("\n", " ");
            if (shortText.Length > 30) shortText = shortText.Substring(0, 27) + "...";
            return $"{shortText} [{status}] {lastUpdate:dd.MM.yyyy}";
        }

        public string GetFullInfo()
        {
            return $"Текст:\n{text}\nСтатус: {status}\nДата изменения: {lastUpdate:dd.MM.yyyy HH:mm}";
        }
    }
}