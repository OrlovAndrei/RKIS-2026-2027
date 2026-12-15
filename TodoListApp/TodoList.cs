using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> _items;

        public int Count => _items.Count;

        public TodoList()
        {
            _items = new List<TodoItem>();
        }

        public void Add(TodoItem item)
        {
            _items.Add(item);
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс.");
                return;
            }
            _items.RemoveAt(index);
            Console.WriteLine($"Задача {index} удалена.");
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

        public void Insert(int index, TodoItem item)
        {
            if (index < 0 || index > _items.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс.");
                return;
            }
            _items.Insert(index, item);
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}