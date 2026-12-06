using System;

class UpdateCommand : ICommand
{
    public int Index { get; set; }
    public string? Text { get; set; }
    public bool Succeeded { get; private set; }

    private string? oldText;

    public void Execute()
    {
        Succeeded = false;

        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        TodoItem? item = AppInfo.Todos.GetItem(Index);
        if (item != null && !string.IsNullOrWhiteSpace(Text))
        {
            oldText = item.Text;
            item.UpdateText(Text);

            if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
            {
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
            }

            Succeeded = true;
            Console.WriteLine($"Задача {Index + 1} успешно обновлена!");
        }
        else
        {
            Console.WriteLine("Неверный формат или номер задачи. Используйте: update <номер> \"новый текст\"");
        }
    }

    public void Unexecute()
    {
        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        TodoItem? item = AppInfo.Todos.GetItem(Index);
        if (item != null && oldText != null)
        {
            item.UpdateText(oldText);

            if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
            {
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
            }

            Console.WriteLine($"Отменено изменение задачи {Index + 1}.");
        }
    }
}
