namespace TodoListApp
{
    internal class TodoItem
    {
        private const int PreviewLength = 30;

        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text;
            Status = TodoStatus.NotStarted;
            LastUpdate = DateTime.Now;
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
            return GetShortInfo(true, true);
        }

        public string GetShortInfo(bool showStatus, bool showDate)
        {
            string preview = Text.Replace('\n', ' ').Replace('\t', ' ');
            if (preview.Length > PreviewLength)
                preview = preview[..PreviewLength] + "...";

            string result = $"{preview,-33}";
            if (showStatus)
                result += $" | {GetStatusText(),-12}";
            if (showDate)
                result += $" | {LastUpdate:dd.MM.yyyy HH:mm:ss}";

            return result;
        }

        private string GetStatusText()
        {
            switch (Status)
            {
                case TodoStatus.NotStarted: return "не начато";
                case TodoStatus.InProgress: return "в процессе";
                case TodoStatus.Completed: return "выполнено";
                case TodoStatus.Postponed: return "отложено";
                case TodoStatus.Failed: return "провалено";
                default: return "неизвестно";
            }
        }

        public string GetFullInfo()
        {
            return $"{Text}\nСтатус: {GetStatusText()}\nДата изменения: {LastUpdate:dd.MM.yyyy HH:mm:ss}";
        }

        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            Text = text;
            Status = status;
            LastUpdate = lastUpdate;
        }
    }
}
