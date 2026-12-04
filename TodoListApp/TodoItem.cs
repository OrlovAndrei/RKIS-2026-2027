using System;

namespace TodoListApp
{
    public class TodoItem
    {
        public const string DateFormat = "yyyy-MM-dd HH:mm";

        public string Text { get; private set; }
        public bool IsDone { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text ?? string.Empty;
            IsDone = false;
            LastUpdate = DateTime.Now;
        }

        public TodoItem(string text, bool isDone, DateTime lastUpdate)
        {
            Text = text ?? string.Empty;
            IsDone = isDone;
            LastUpdate = lastUpdate;
        }

        public void MarkDone()
        {
            IsDone = true;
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
            return IsDone ? "выполнена" : "не выполнена";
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

