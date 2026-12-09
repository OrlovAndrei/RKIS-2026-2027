internal sealed class TaskArrays
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private string?[] todos = new string?[InitialCapacity];
    private bool[] statuses = new bool[InitialCapacity];
    private DateTime[] dates = new DateTime[InitialCapacity];

    public int Count { get; private set; }

    public void Add(string text)
    {
        if (Count == todos.Length)
            IncreaseArrays();

        todos[Count] = text;
        statuses[Count] = false;
        dates[Count] = DateTime.Now;
        Count++;
    }

    public (string Text, bool IsDone, DateTime Date) Get(int index)
        => (todos[index]!, statuses[index], dates[index]);

    public void MarkDone(int index)
    {
        statuses[index] = true;
        dates[index] = DateTime.Now;
    }

    public void Update(int index, string text)
    {
        todos[index] = text;
        dates[index] = DateTime.Now;
    }

    public void Delete(int index)
    {
        for (int i = index; i < Count - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        Count--;
        todos[Count] = null;
        statuses[Count] = false;
        dates[Count] = default;
    }

    private void IncreaseArrays()
    {
        int capacity = todos.Length * GrowthFactor;
        Array.Resize(ref todos, capacity);
        Array.Resize(ref statuses, capacity);
        Array.Resize(ref dates, capacity);
    }
}
