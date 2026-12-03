using System;

namespace TodoListApp
{
    public enum TodoStatus
    {
        NotStarted,  // Не начато
        InProgress,  // В процессе
        Completed,   // Выполнено
        Postponed,   // Отложено
        Failed       // Провалено
    }

    public class TodoItem
    {
        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text;
            Status = TodoStatus.NotStarted;
            LastUpdate = DateTime.Now;
        }

        // Конструктор для загрузки задачи из файла
        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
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
            Text = newText;
            LastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            string rawText = Text.Replace("\n", " ");
            string truncatedText = rawText.Length > 30
                ? rawText.Substring(0, 27) + "..."
                : rawText;

            string statusText = Status switch
            {
                TodoStatus.NotStarted => "Не начато",
                TodoStatus.InProgress => "В процессе",
                TodoStatus.Completed => "Выполнено",
                TodoStatus.Postponed => "Отложено",
                TodoStatus.Failed => "Провалено",
                _ => "Неизвестно"
            };

            return $"Задача: {truncatedText,-33} | Статус: {statusText,-13} | Дата: {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetFullInfo()
        {
            return $"Полный текст:\n{Text}\nСтатус: {Status}\nДата изменения: {LastUpdate:dd.MM.yyyy HH:mm:ss}";
        }
    }
}