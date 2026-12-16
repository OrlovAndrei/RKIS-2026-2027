using System;

namespace TodoListApp
{
    public class TodoItem
    {
        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text, TodoStatus status = TodoStatus.NotStarted, DateTime? lastUpdate = null)
        {
            Text = text;
            Status = status;
            LastUpdate = lastUpdate ?? DateTime.Now;
        }

        public void SetStatus(TodoStatus newStatus)
        {
            Status = newStatus;
            LastUpdate = DateTime.Now;
        }

        
        public void MarkDone()
        {
            SetStatus(TodoStatus.Completed);
        }

        public void UpdateText(string newText)
        {
            Text = newText;
            LastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            string displayText = Text.Replace("\n", " ");
            if (displayText.Length > 30)
            {
                displayText = displayText.Substring(0, 27) + "...";
            }
            return $"{displayText,-30} | {GetStatusText(),-12} | {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetFullInfo()
        {
            return $"Текст:\n{Text}\n\nСтатус: {GetStatusText()}\nДата изменения: {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetStatusText()
        {
            return Status switch
            {
                TodoStatus.NotStarted => "не начато",
                TodoStatus.InProgress => "в процессе",
                TodoStatus.Completed => "выполнено",
                TodoStatus.Postponed => "отложено",
                TodoStatus.Failed => "провалено",
                _ => "неизвестно"
            };
        }



    }


}