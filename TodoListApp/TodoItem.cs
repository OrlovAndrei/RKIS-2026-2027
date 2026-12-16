using System;

namespace TodoListApp
{
    public class TodoItem
    {
        private string text;
        private bool isDone;
        private DateTime lastUpdate;

        public string Text 
        { 
            get { return text; } 
            private set { text = value; } 
        }
        
        public bool IsDone 
        { 
            get { return isDone; } 
            private set { isDone = value; } 
        }

        public DateTime LastUpdate 
        { 
            get { return lastUpdate; } 
            private set { lastUpdate = value; }
        }

        public TodoItem(string text)
        {
            text = text;
            isDone = false;
            lastUpdate = DateTime.Now;
        }

        public void MarkDone()
        {
            isDone = true;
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
            if (shortText.Length > 30)
            {
                shortText = shortText.Substring(0, 27) + "...";
            }

            string status = isDone ? "сделано" : "не сделано";
            return $"{shortText} [{status}] {lastUpdate:dd.MM.yyyy}";
        }

        public string GetFullInfo()
        {
            string status = isDone ? "выполнена" : "не выполнена";
            return $"Текст:\n{text}\nСтатус: {status}\nДата изменения: {lastUpdate:dd.MM.yyyy HH:mm}";
        }
    }
}