namespace TodoListApp.Commands;

/// <summary>
/// Вывод списка задач с настраиваемыми столбцами.
/// </summary>
public class ViewCommand : ICommand
{
    public bool ShowIndex { get; set; }

    public bool ShowStatus { get; set; }

    public bool ShowDate { get; set; }

    public void Execute()
    {
        TodoListView.Print(AppInfo.Todos, ShowIndex, ShowStatus, ShowDate);
    }

    public void Unexecute()
    {
        // Просмотр не изменяет данные.
    }
}