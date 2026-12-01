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
            Text = text;
            Status = TodoStatus.NotStarted;
            LastUpdate = DateTime.Now;
        }

        /// <summary>Конструктор для восстановления задачи из файла.</summary>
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

        /// <summary>Копия задачи для снимка состояния (undo/redo).</summary>
        public TodoItem Clone()
        {
            return new TodoItem(Text, Status, LastUpdate);
        }

        public string GetShortInfo()
        {
            return $"{FormatShortText(Text)} [{GetStatusText(Status)}] {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetFullInfo()
        {
            return $"Текст:{Environment.NewLine}{Text}{Environment.NewLine}" +
                   $"Статус: {GetStatusText(Status)}{Environment.NewLine}" +
                   $"Дата: {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public static string GetStatusText(TodoStatus status)
        {
            switch (status)
            {
                case TodoStatus.NotStarted:
                    return "не начато";
                case TodoStatus.InProgress:
                    return "в процессе";
                case TodoStatus.Completed:
                    return "выполнено";
                case TodoStatus.Postponed:
                    return "отложено";
                case TodoStatus.Failed:
                    return "провалено";
                default:
                    return status.ToString();
            }
        }

        private static string FormatShortText(string text)
        {
            string singleLine = text.Replace("\r", " ").Replace("\n", " ");
            return singleLine.Length > 30 ? singleLine.Substring(0, 30) + "..." : singleLine;
        }
    }
}