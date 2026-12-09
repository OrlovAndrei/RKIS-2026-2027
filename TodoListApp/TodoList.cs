using System.Collections;

internal sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items;

    public TodoList() : this(new List<TodoItem>()) { }
    internal TodoList(List<TodoItem> items) => this.items = items;

    public int Count => items.Count;
    public TodoItem this[int index] => items[index];

    public void Add(TodoItem item) => items.Add(item);
    internal void Insert(int index, TodoItem item) => items.Insert(index, item);
    internal void Restore(int index, TodoItem state, bool isStatusChange) => items[index] = state.Copy();
    public void Update(int index, string text) => this[index].UpdateText(text);
    public void Delete(int index) => items.RemoveAt(index);
    public void SetStatus(int index, TodoStatus status) => this[index].SetStatus(status);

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
