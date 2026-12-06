using System;
using System.Text;

class AddCommand : ICommand
{
    public string? Text { get; set; }
    public bool IsMultiline { get; set; }
    public bool Succeeded { get; private set; }

    private TodoItem? addedItem;
    private int addedIndex = -1;

    public void Execute()
    {
        Succeeded = false;

        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        if (addedItem == null)
        {
            string? task = Text;

            if (IsMultiline)
            {
                task = ReadMultilineText();
            }

            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Неверный формат. Используйте: add \"текст задачи\" или add --multiline");
                return;
            }

            addedItem = new TodoItem(task);
        }

        AppInfo.Todos.Add(addedItem);
        addedIndex = AppInfo.Todos.Count - 1;

        if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
        {
            FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
        }

        Succeeded = true;
        Console.WriteLine("Задача успешно добавлена!");
    }

    public void Unexecute()
    {
        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        if (addedItem != null && addedIndex >= 0 && addedIndex < AppInfo.Todos.Count)
        {
            AppInfo.Todos.Delete(addedIndex);

            if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
            {
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
            }

            Console.WriteLine($"Отменено добавление задачи \"{addedItem.GetShortText()}\".");
        }
    }

    private string ReadMultilineText()
    {
        Console.WriteLine("Введите текст задачи построчно, для завершения введите !end");
        StringBuilder sb = new StringBuilder();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line == null || line.Trim() == "!end")
            {
                break;
            }

            if (sb.Length > 0)
            {
                sb.Append('\n');
            }
            sb.Append(line);
        }

        return sb.ToString();
    }
}
