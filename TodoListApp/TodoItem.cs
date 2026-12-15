using System;

namespace TodoListApp
{
    public class TodoItem
    {
        public string Text { get; private set; }
        public bool IsDone { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text, bool isDone = false, DateTime? lastUpdate = null)
        {
            Text = text;
            IsDone = isDone;
            LastUpdate = lastUpdate ?? DateTime.Now;
        }

        public void MarkDone()
        {
            IsDone = true;
            LastUpdate = DateTime.Now;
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
            string status = IsDone ? "сделано" : "не сделано";
            return $"{displayText,-30} | {status,-12} | {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetFullInfo()
        {
            string status = IsDone ? "выполнена" : "не выполнена";
            return $"Текст:\n{Text}\n\nСтатус: {status}\nДата изменения: {LastUpdate:dd.MM.yyyy HH:mm}";
        }




    }






}