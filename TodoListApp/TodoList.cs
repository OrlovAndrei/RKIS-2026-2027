using System.Collections;

namespace TodoListApp
{
    internal class TodoList : IEnumerable<TodoItem>
    {
        private readonly List<TodoItem> _items = new List<TodoItem>();

        public int Count => _items.Count;

        public void Add(TodoItem item)
        {
            _items.Add(item);
        }

        public TodoItem? this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    return null;

                return _items[index];
            }
        }

        public void Delete(int index)
        {
            if (this[index] == null)
                return;

            _items.RemoveAt(index);
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            for (int i = 0; i < Count; i++)
            {
                if (showIndex)
                    Console.Write($"{i,5} | ");

                Console.WriteLine(_items[i].GetShortInfo(showStatus, showDate));
            }
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            foreach (TodoItem item in _items)
                yield return item;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void SetStatus(int index, TodoStatus status)
        {
            this[index]?.SetStatus(status);
        }
    }
}
