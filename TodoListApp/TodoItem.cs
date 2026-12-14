using System;

namespace TodoListApp
{
    public class TodoItem
    {
        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));
            Text = text;
            Status = TodoStatus.NotStarted;
            LastUpdate = DateTime.Now;
        }

        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст задачи не может быть пустым.", nameof(text));
            Text = text;
            Status = status;
            LastUpdate = lastUpdate;
        }

        public void SetStatus(TodoStatus status)
        {
            Status = status;
            LastUpdate = DateTime.Now;
        }

        public void UpdateText(string newText)
        {
            if (string.IsNullOrWhiteSpace(newText))
                throw new ArgumentException("Текст задачи не может быть пустым.", nameof(newText));
            Text = newText;
            LastUpdate = DateTime.Now;
        }

        public string GetFullInfo()
        {
            return $"Полный текст задачи:\n{Text}\nСтатус: {Status}\nДата изменения: {LastUpdate:dd.MM.yyyy HH:mm}";
        }
    }
}
