namespace TodoListApp.Commands;

/// <summary>
/// Вывод списка задач с настраиваемыми столбцами.
/// </summary>
public class ViewCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;

    public bool ShowIndex { get; set; }

    public bool ShowStatus { get; set; }

    public bool ShowDate { get; set; }

    public void Execute()
    {
        TodoList.View(ShowIndex, ShowStatus, ShowDate);
    }
}