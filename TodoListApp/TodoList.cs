
using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private readonly List<TodoItem> _items = new List<TodoItem>();

        public event Action<TodoItem>? OnTodoAdded;
        public event Action<TodoItem>? OnTodoDeleted;
        public event Action<TodoItem>? OnTodoUpdated;
        public event Action<TodoItem>? OnStatusChanged;

        public int Count => _items.Count;

        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count)
                    return null!;

                return _items[index];
            }
            set
            {
                if (index >= 0 && index < _items.Count && value != null)
                {
                    _items[index] = value;
                    OnTodoUpdated?.Invoke(value);
                }
            }
        }

        public void Add(TodoItem item)
        {
            if (item != null)
            {
                _items.Add(item);
                OnTodoAdded?.Invoke(item);
            }
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
                return null!;

            return _items[index];
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
                return false;

            TodoItem item = _items[index];
            _items.RemoveAt(index);

            OnTodoDeleted?.Invoke(item);
            return true;
        }

        public bool Update(int index, TodoItem item)
        {
            if (index < 0 || index >= _items.Count || item == null)
                return false;

            _items[index] = item;
            OnTodoUpdated?.Invoke(item);
            return true;
        }

        public bool SetStatus(int index, TodoStatus status)
        {
            if (index < 0 || index >= _items.Count)
                return false;

            TodoItem item = _items[index];
            item.SetStatus(status);

            OnStatusChanged?.Invoke(item);
            return true;
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
