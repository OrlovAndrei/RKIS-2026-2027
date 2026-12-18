namespace TodoList;
internal sealed class ViewCommand : ICommand
{
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }

    public void Execute()
    {
        if (AppInfo.Todos.Count == 0) { Console.WriteLine("Список задач пуст."); return; }
        string header = ShowIndex ? $"{"Индекс",-7} | " : "";
        header += $"{"Задача",-33}";
        if (ShowStatus) header += $" | {"Статус",-12}";
        if (ShowDate) header += " | Дата изменения";
        Console.WriteLine(header);
        int index = 0;
        foreach (var item in AppInfo.Todos)
        {
            string text = item.GetShortInfo();
            string row = ShowIndex ? $"{index,-7} | " : "";
            row += $"{text,-33}";
            if (ShowStatus) row += $" | {item.Status,-12}";
            if (ShowDate) row += $" | {item.LastUpdate:dd.MM.yyyy HH:mm}";
            Console.WriteLine(row);
            index++;
        }
    }
}
