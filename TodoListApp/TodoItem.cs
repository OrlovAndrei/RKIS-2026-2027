using System;

namespace TodoListApp
{
    public class TodoItem
    {
        public string Text { get; private set; }
        public bool IsDone { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text)
        {
            Text = text;
            IsDone = false;
            LastUpdate = DateTime.Now;
        }

        /// <summary>Конструктор для восстановления задачи из файла.</summary>
        public TodoItem(string text, bool isDone, DateTime lastUpdate)
        {
            Text = text;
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
            Text = newText;
            LastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            return $"{FormatShortText(Text)} [{(IsDone ? "сделано" : "не сделано")}] {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetFullInfo()
        {
            return $"Текст:{Environment.NewLine}{Text}{Environment.NewLine}" +
                   $"Статус: {(IsDone ? "выполнена" : "не выполнена")}{Environment.NewLine}" +
                   $"Дата: {LastUpdate:dd.MM.yyyy HH:mm}";
        }

        private static string FormatShortText(string text)
        {
            string singleLine = text.Replace("\r", " ").Replace("\n", " ");
            return singleLine.Length > 30 ? singleLine.Substring(0, 30) + "..." : singleLine;
        }
    }
}
