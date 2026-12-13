
using System;

namespace TodoListApp
{
    class TodoList
    {
        const int InitialCapacity = 2;
        const int ArrayGrowthFactor = 2;
        const int MaxTextLength = 30;

        private TodoItem[] _items;
        private int _count;

        public TodoList()
        {
            _items = new TodoItem[InitialCapacity];
            _count = 0;
        }

        public void Add(TodoItem item)
        {
            if (_count == _items.Length)
            {
                IncreaseArray(_items, item);
            }
            else
            {
                _items[_count] = item;
            }

            _count++;

            Console.WriteLine("Задача добавлена");
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _count)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;

            _items[_count] = null!;

            Console.WriteLine("Задача удалена");
        }

        public TodoItem? GetItem(int index)
        {
            if (index < 0 || index >= _count)
                return null;

            return _items[index];
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (showIndex)
                Console.Write($"{"Индекс",-8}");

            Console.Write($"{"Текст задачи",-35}");

            if (showDone)
                Console.Write($"{"Статус",-15}");

            if (showDate)
                Console.Write($"{"Дата изменения",-20}");

            Console.WriteLine();

            for (int i = 0; i < _count; i++)
            {
                TodoItem item = _items[i];

                string text = item.Text.Replace('\n', ' ')
                                       .Replace('\r', ' ');

                if (text.Length > MaxTextLength)
                    text = text.Substring(0, MaxTextLength) + "...";

                string status = item.IsDone
                    ? "Выполнена" : "Не выполнена";

                if (showIndex)
                    Console.Write($"{i + 1,-8}");

                Console.Write($"{text,-35}");

                if (showDone)
                    Console.Write($"{status,-15}");

                if (showDate)
                    Console.Write($"{item.LastUpdate:dd.MM.yyyy HH:mm}");

                Console.WriteLine();
            }
        }

        private void IncreaseArray(TodoItem[] items, TodoItem item)
        {
            TodoItem[] newItems =
                new TodoItem[items.Length * ArrayGrowthFactor];

            for (int i = 0; i < items.Length; i++)
            {
                newItems[i] = items[i];
            }

            newItems[_count] = item;

            _items = newItems;
        }
    }
}
