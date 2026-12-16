namespace TodoListApp
{
    internal class TodoList
    {
        private const int StartSize = 2;
        private const int SizeMultiplier = 2;
        private TodoItem[] _items = new TodoItem[StartSize];
        private int _count;

        public int Count => _count;

        public void Add(TodoItem item)
        {
            if (_count == _items.Length)
                IncreaseArray(_items, item);
            else
                _items[_count] = item;

            _count++;
        }

        private void IncreaseArray(TodoItem[] items, TodoItem item)
        {
            _items = new TodoItem[items.Length * SizeMultiplier];
            for (int i = 0; i < items.Length; i++)
                _items[i] = items[i];

            _items[_count] = item;
        }

        public TodoItem? GetItem(int index)
        {
            if (index < 0 || index >= _count)
                return null;

            return _items[index];
        }

        public void Delete(int index)
        {
            if (GetItem(index) == null)
                return;

            for (int i = index; i < _count - 1; i++)
                _items[i] = _items[i + 1];

            _count--;
            _items[_count] = null!;
        }

        public void View(bool showIndex, bool showDone, bool showDate)
        {
            for (int i = 0; i < _count; i++)
            {
                if (showIndex)
                    Console.Write($"{i,5} | ");

                Console.WriteLine(_items[i].GetShortInfo(showDone, showDate));
            }
        }
    }
}
