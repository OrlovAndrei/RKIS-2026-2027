using System;

namespace TodoListApp
{
    public class TodoItem
    {
        public const string DateFormat = "yyyy-MM-dd HH:mm";

        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text ?? string.Empty;
            Status = TodoStatus.NotStarted;
            LastUpdate = DateTime.Now;
        }

        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            Text = text ?? string.Empty;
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
            Text = newText ?? string.Empty;
            LastUpdate = DateTime.Now;
        }

        public string GetShortText()
        {
            string singleLine = Text.Replace("\r\n", " ").Replace("\n", " ");
            return singleLine.Length > 30 ? singleLine.Substring(0, 30) + "..." : singleLine;
        }

        public string GetStatusText()
        {
            switch (Status)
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
                    return Status.ToString();
            }
        }

        public string GetShortInfo()
        {
            return $"{GetShortText()} | {GetStatusText()} | {LastUpdate.ToString(DateFormat)}";
        }

        public string GetFullInfo()
        {
            return $"{Text}\nСтатус: {GetStatusText()}\nДата последнего изменения: {LastUpdate.ToString(DateFormat)}";
        }
    }
}
