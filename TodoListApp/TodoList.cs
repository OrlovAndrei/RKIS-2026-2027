using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    internal class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> _items;
        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        public int Count
        {
            get { return _items.Count; }
        }

        public TodoList(int initialCapacity = 2)
        {
            _items = new List<TodoItem>();
        }

        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _items.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }
                _items[index] = value;
            }
        }
        public void Add(TodoItem item)
        {
            _items.Add(item);
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Задачи с таким номером нет");
                return;
            }
            _items.RemoveAt(index);
        }

        public void SetStatus(int index, TodoStatus status)
        {
            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Задачи с таким номером нет");
                return;
            }
            _items[index].SetStatus(status);
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return null;
            }
            return _items[index];
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Список задач пуст");
                return;
            }

            if (showIndex) Console.Write($" {"ID",-4} ");
            if (showStatus) Console.Write($" {"Статус",-12} ");
            if (showDate) Console.Write($" {"Дата изменения",-16} ");
            Console.WriteLine($" {"Текст задачи",-30} ");

            int i = 0;
            foreach (TodoItem item in this)
            {
                if (showIndex) Console.Write($" {i + 1,-4} ");

                if (showStatus)
                {
                    string st = GetStatusTranslate(_items[i].IsDone);
                    Console.Write($" {st,-12} ");
                }

                if (showDate)
                {
                    Console.Write($" {item.LastUpdate,-16:dd.MM.yyyy HH:mm} ");
                }

                string shortInfo = item.GetShortInfo();
                Console.WriteLine($" {shortInfo,-30} ");
                i++;
            }
        }

        private static string GetStatusTranslate(TodoStatus status)
        {
            switch (status)
            {
                case TodoStatus.NotStarted:  return "Не начато";
                case TodoStatus.InProgress:  return "В процессе";
                case TodoStatus.Completed:   return "Выполнено";
                case TodoStatus.Postponed:   return "Отложено";
                case TodoStatus.Failed:      return "Провалено";
                default:                     return "Неизвестно";
            }
        }
        
        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
