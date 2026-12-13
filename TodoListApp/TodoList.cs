using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private readonly List<TodoItem> _items = new List<TodoItem>();

        public int Count => _items.Count;

        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count)
                {
                    return null!;
                }
                return _items[index];
            }
            set
            {
                if (index >= 0 && index < _items.Count)
                {
                    _items[index] = value;
                }
            }
        }

        public void Add(TodoItem item)
        {
            if (item != null)
            {
                _items.Add(item);
            }
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return null!;
            }
            return _items[index];
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return false;
            }

            _items.RemoveAt(index);
            return true;
        }

        public bool SetStatus(int index, TodoStatus status)
        {
            if (index < 0 || index >= _items.Count)
            {
                return false;
            }

            _items[index].SetStatus(status);
            return true;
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