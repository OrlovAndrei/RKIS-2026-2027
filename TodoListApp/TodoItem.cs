using System;

namespace TodoListApp
{
    internal class TodoItem
    {
        private const int MaxTextLength = 30;
        private const string TextTruncationSuffix = "...";
        private const char NewLineChar = '\n';

        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text;
            Status = TodoStatus.NotStarted;
            LastUpdate = DateTime.Now;
        }

        // Конструктор для восстановления задачи из файла
        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            Text = text;
            Status = status;
            LastUpdate = lastUpdate;
        }

        // Изменяет статус задачи и обновляет дату
        public void SetStatus(TodoStatus status)
        {
            Status = status;
            LastUpdate = DateTime.Now;
        }

        // Изменяет текст и обновляет дату
        public void UpdateText(string newText)
        {
            Text = newText;
            LastUpdate = DateTime.Now;
        }

        // Краткая информация: первые 30 символов текста, статус, дата
        public string GetShortInfo()
        {
            string shortText = Text.Replace(NewLineChar, ' ');
            if (shortText.Length > MaxTextLength)
                shortText = shortText.Substring(0, MaxTextLength) + TextTruncationSuffix;

            return $"{shortText} {Status} {LastUpdate}";
        }

        // Полное описание: весь текст, статус, дата последнего изменения
        public string GetFullInfo()
        {
            return $"{Text}\nСтатус: {Status}\nДата последнего изменения: {LastUpdate}";
        }
    }
}
