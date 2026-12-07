using System;

namespace TodoListApp
{
    internal class TodoItem
    {
        private const int MaxTextLength = 30;
        private const string TextTruncationSuffix = "...";
        private const char NewLineChar = '\n';
        private const string ShortStatusDoneText = "сделано";
        private const string ShortStatusNotDoneText = "не сделано";
        private const string FullStatusDoneText = "выполнена";
        private const string FullStatusNotDoneText = "не выполнена";

        public string Text { get; private set; }
        public bool IsDone { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text;
            IsDone = false;
            LastUpdate = DateTime.Now;
        }

        // Конструктор для восстановления задачи из файла
        public TodoItem(string text, bool isDone, DateTime lastUpdate)
        {
            Text = text;
            IsDone = isDone;
            LastUpdate = lastUpdate;
        }

        // Отмечает задачу выполненной и обновляет дату
        public void MarkDone()
        {
            IsDone = true;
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

            string statusText = IsDone ? ShortStatusDoneText : ShortStatusNotDoneText;
            return $"{shortText} {statusText} {LastUpdate}";
        }

        // Полное описание: весь текст, статус, дата последнего изменения
        public string GetFullInfo()
        {
            string statusText = IsDone ? FullStatusDoneText : FullStatusNotDoneText;
            return $"{Text}\nСтатус: {statusText}\nДата последнего изменения: {LastUpdate}";
        }
    }
}
