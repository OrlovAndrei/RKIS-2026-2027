using System;

namespace TodoListApp
{
    public class TodoList
    {
        private TodoItem[] _items;
        private int _count;

        public int Count => _count;

        public TodoList()
        {
            _items = new TodoItem[2];
            _count = 0;
        }

        public void Add(TodoItem item)
        {
            if (_count >= _items.Length)
            {
                IncreaseArray();
            }
            _items[_count] = item;
            _count++;
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= _count || _items[index] == null)
            {
                return false;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _items[_count - 1] = null!;
            _count--;
            return true;
        }

        public TodoItem GetItem(int index)
        {
            if (index < 0 || index >= _count)
            {
                return null!;
            }
            return _items[index];
        }

        private void IncreaseArray()
        {
            TodoItem[] newItems = new TodoItem[_items.Length * 2];
            for (int i = 0; i < _items.Length; i++)
            {
                newItems[i] = _items[i];
            }
            _items = newItems;
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            if (_count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            if (!showIndex && !showDone && !showDate)
            {
                for (int i = 0; i < _count; i++)
                {
                    string text = _items[i].Text ?? "";
                    if (text.Length > 30)
                    {
                        text = text.Substring(0, 30) + "...";
                    }
                    Console.WriteLine($"- {text}");
                }
                return;
            }

            Console.WriteLine("\nСписок задач (таблица):");
            for (int i = 0; i < _count; i++)
            {
                TodoItem item = _items[i];
                string row = "| ";
                if (showIndex)
                {
                    row += $"ID: {i + 1,-3} | ";
                }
                if (showDone)
                {
                    string statusStr = item.IsDone ? "[Выполнена]" : "[Не выполнена]";
                    row += $"{statusStr,-14} | ";
                }
                if (showDate)
                {
                    row += $"Изменено: {item.LastUpdate:dd.MM.yyyy HH:mm} | ";
                }

                string taskText = item.Text ?? "";
                if (taskText.Length > 30)
                {
                    taskText = taskText.Substring(0, 30) + "...";
                }
                taskText = taskText.Replace("\r\n", " ").Replace("\n", " ");
                row += $"Задача: {taskText,-30} |";
                Console.WriteLine(row);
            }
        }
    }
}