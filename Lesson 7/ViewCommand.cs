namespace TodoList;
internal sealed class ViewCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.Todos.Count == 0) { Console.WriteLine("Список задач пуст."); return; }
        int index = 0; foreach (var item in AppInfo.Todos) Console.WriteLine($"{index++} | {item.Text.Replace('\n', ' ')} | {item.Status} | {item.LastUpdate:dd.MM.yyyy HH:mm}");
    }
}
