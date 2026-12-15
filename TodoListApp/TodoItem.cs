using System;

namespace TodoList
{
    public class TodoItem
    {
        // Приватные поля (требование инкапсуляции)
        private string _text;
        private TodoStatus _status; 
        private DateTime _lastUpdate;

        // Публичные свойства для доступа извне
        public string Text { get { return _text; } }
        public DateTime LastUpdate { get { return _lastUpdate; } }
        
        public TodoStatus Status 
        { 
            get { return _status; } 
            set { _status = value; } // Добавили set, чтобы TodoList мог менять статус
        }

        // Конструктор
        public TodoItem(string text)
        {
            _text = text;
            _status = TodoStatus.NotStarted; // По умолчанию "Не начато"
            _lastUpdate = DateTime.Now;
        }

        public TodoItem(string text,TodoStatus status, DateTime lastUpdate)
        {
            _text = text;
            _status = status;        
            _lastUpdate = lastUpdate;
        }

        // Методы

        public void UpdateText(string newText)
        {
            _text = newText;
            _lastUpdate = DateTime.Now;
        }

        public void UpdateStatus(TodoStatus newStatus)
        {
            _status = newStatus;
            _lastUpdate = DateTime.Now;
        }

        public string GetShortInfo()
        {
            // Заменяем переносы строк на пробелы, чтобы таблица не сломалась
            string cleanText = _text.Replace("\n", " ");
            string shortText = cleanText.Length > 30 ? cleanText.Substring(0, 30) + "..." : cleanText;
            // Переводим статус на русский
            string statusRu = _status switch
            {
              TodoStatus.NotStarted => "[ ] Не начато",
              TodoStatus.InProgress => "[~] В процессе",
              TodoStatus.Completed  => "[V] Выполнено",
              TodoStatus.Postponed  => "[P] Отложено",
              TodoStatus.Failed     => "[X] Провалено",
              _ => "Неизвестно"
            };
            return $"{shortText,-35} | {statusRu} | {_lastUpdate:dd.MM.yyyy HH:mm}";
        }

        public string GetFullInfo()
        {
             // Переводим статус на русский
            string statusRu = _status switch
            {
              TodoStatus.NotStarted => "[ ] Не начато",
              TodoStatus.InProgress => "[~] В процессе",
              TodoStatus.Completed  => "[V] Выполнено",
              TodoStatus.Postponed  => "[P] Отложено",
              TodoStatus.Failed     => "[X] Провалено",
              _ => "Неизвестно"
            };
            return $"=== Полный текст задачи ===\n{_text}\n===========================\n" +
                   $"Статус: {statusRu}\n" +
                   $"Дата изменения: {_lastUpdate:dd.MM.yyyy HH:mm}";
        }
    }
}