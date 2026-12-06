using System;

class StatusCommand : ICommand
{
    public int Index { get; set; }
    public TodoStatus Status { get; set; }
    public bool Succeeded { get; private set; }

    private TodoStatus oldStatus;

    public void Execute()
    {
        Succeeded = false;

        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        TodoItem? item = AppInfo.Todos.GetItem(Index);
        if (item != null)
        {
            oldStatus = item.Status;
            AppInfo.Todos.SetStatus(Index, Status);

            if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
            {
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
            }

            Succeeded = true;
            Console.WriteLine($"Статус задачи \"{item.GetShortText()}\" изменён на \"{item.GetStatusText()}\".");
        }
        else
        {
            Console.WriteLine("Неверный номер задачи. Используйте: status <номер> <статус>");
        }
    }

    public void Unexecute()
    {
        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        TodoItem? item = AppInfo.Todos.GetItem(Index);
        if (item != null)
        {
            AppInfo.Todos.SetStatus(Index, oldStatus);

            if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
            {
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
            }

            Console.WriteLine($"Отменено изменение статуса задачи \"{item.GetShortText()}\" на \"{item.GetStatusText()}\".");
        }
    }
}
