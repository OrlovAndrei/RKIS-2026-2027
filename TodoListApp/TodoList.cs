using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> _items;

        public event Action<TodoItem> OnTodoAdded;
        public event Action<TodoItem> OnTodoDeleted;
        public event Action<TodoItem> OnTodoUpdated;
        public event Action<TodoItem> OnStatusChanged;

        public int Count => _items.Count;

        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        public void Add(TodoItem item)
        {
            _items.Add(item);
            OnTodoAdded?.Invoke(item);
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс.");
                return;
            }
            TodoItem removed = _items[index];
            _items.RemoveAt(index);
            OnTodoDeleted?.Invoke(removed);
            Console.WriteLine($"Задача {index} удалена.");
        }

        public void Insert(int index, TodoItem item)
        {
            if (index < 0 || index > _items.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс.");
                return;
            }
            _items.Insert(index, item);
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _items.Count) return null;
            return _items[index];
        }

        public TodoItem this[int index]
        {
            get => GetItem(index);
        }

        public void NotifyUpdated(TodoItem item)
        {
            OnTodoUpdated?.Invoke(item);
        }

        public void NotifyStatusChanged(TodoItem item)
        {
            OnStatusChanged?.Invoke(item);
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
                yield return _items[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}