using System.Collections;

internal sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items;

    public TodoList() : this(new List<TodoItem>()) { }
    internal TodoList(List<TodoItem> items) => this.items = items;

    public int Count => items.Count;
    public TodoItem this[int index] => items[index];

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;

    public void Add(TodoItem item) => Insert(Count, item);

    internal void Insert(int index, TodoItem item)
    {
        items.Insert(index, item);
        OnTodoAdded?.Invoke(item);
    }

    internal void Restore(int index, TodoItem state, bool isStatusChange)
    {
        TodoItem item = state.Copy();
        items[index] = item;
        if (isStatusChange)
            OnStatusChanged?.Invoke(item);
        else
            OnTodoUpdated?.Invoke(item);
    }

    public void Update(int index, string text)
    {
        TodoItem item = this[index];
        item.UpdateText(text);
        OnTodoUpdated?.Invoke(item);
    }

    public void Delete(int index)
    {
        TodoItem item = this[index];
        items.RemoveAt(index);
        OnTodoDeleted?.Invoke(item);
    }

    public void SetStatus(int index, TodoStatus status)
    {
        TodoItem item = this[index];
        item.SetStatus(status);
        OnStatusChanged?.Invoke(item);
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        TaskDisplay.Header(showIndex, showDone, showDate);
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = this[i];
            TaskDisplay.Row(i.ToString(), TaskDisplay.Shorten(item.Text), item.StatusLabel,
                TaskDisplay.Date(item.LastUpdate), showIndex, showDone, showDate);
        }
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
