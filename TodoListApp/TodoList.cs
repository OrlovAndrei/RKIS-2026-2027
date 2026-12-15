using System;
using System.Collections;      // Нужно для IEnumerable
using System.Collections.Generic; // Нужно для List<T>

namespace TodoList
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> _items;

        public TodoList()
        {
            _items = new List<TodoItem>();
            
        }
        public int Count => _items.Count; // свойство для получения количества задач
        
        public void Add(TodoItem item)
        {
            _items.Add(item);
        }
        
        public void Delete(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Ошибка: Неверный индекс задачи.");
                return;
            }
            _items.RemoveAt(index);
        }

        // Индексатор
        public TodoItem this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _items[index];
            }
        }
        // Метод изменения статуса
        public void SetStatus(int index, TodoStatus status)
        {
            if (index < 0 || index >= _items.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            
            // Вызываем метод из TodoItem
            _items[index].UpdateStatus(status);
        }
        
        // Итератор с yield return для foreach
         public IEnumerator<TodoItem> GetEnumerator()
        {
            foreach (var item in _items)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }   
    }
}