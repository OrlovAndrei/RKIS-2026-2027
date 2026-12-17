using System;
using System.Collections;
using System.Collections.Generic;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> items;

        public int Count => items.Count;

        public TodoList()
        {
            items = new List<TodoItem>();
        }

        public void Add(TodoItem item)
        {
            items.Add(item);
        }

        public void Delete(int index)
        {
            if (index < 0  || index >= items.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс.");
                return;
            }
            items.RemoveAt(index);
            Console.WriteLine($"Задача {index} удалена.");
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0   || index >= items.Count) return null;
            return items[index];
        }

        public TodoItem this[int index]
        {
            get => GetItem(index);
        }

        public void Insert(int index, TodoItem item)
        {
            if (index < 0 || index > items.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс.");
                return;
            }
            items.Insert(index, item);
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            for (int i = 0; i < items.Count; i++)
            {
                yield return items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}