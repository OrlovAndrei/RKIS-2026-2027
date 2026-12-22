using System.Text;

namespace TodoListApp;

internal abstract class TodoChangeCommand : ICommand
{
    public required TodoList TodoList { get; init; }

    public void Execute()
    {
        string? message = Change();
        if (message != null)
        {
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine(message);
        }
    }

    protected abstract string? Change();
}

internal class AddCommand : TodoChangeCommand
{
    private const string MultilineEnd = "!end";

    public string? Text { get; init; }
    public bool IsMultiline { get; init; }

    protected override string? Change()
    {
        string? text = IsMultiline ? ReadMultilineTask() : Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Введите текст в кавычках или используйте add -m.");
            return null;
        }

        TodoList.Add(new TodoItem(text));
        return "Задача добавлена.";
    }

    private static string? ReadMultilineTask()
    {
        Console.WriteLine("Введите текст задачи. Для завершения введите !end.");
        var text = new StringBuilder();
        bool firstLine = true;

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null)
            {
                return null;
            }

            if (line == MultilineEnd)
            {
                return text.ToString();
            }

            if (!firstLine)
            {
                text.Append('\n');
            }

            text.Append(line);
            firstLine = false;
        }
    }
}

internal class ViewCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }

    public void Execute()
    {
        TodoList.View(ShowIndex, ShowStatus, ShowDate);
    }
}

internal class ReadCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        Console.WriteLine(item?.GetFullInfo() ?? "Нет задачи с таким индексом.");
    }
}

internal class DoneCommand : TodoChangeCommand
{
    public int Index { get; init; }

    protected override string? Change()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item == null)
        {
            Console.WriteLine("Нет задачи с таким индексом.");
            return null;
        }

        item.MarkDone();
        return "Задача выполнена.";
    }
}

internal class UpdateCommand : TodoChangeCommand
{
    public int Index { get; init; }
    public required string Text { get; init; }

    protected override string? Change()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item == null)
        {
            Console.WriteLine("Нет задачи с таким индексом.");
            return null;
        }

        item.UpdateText(Text);
        return "Задача изменена.";
    }
}

internal class DeleteCommand : TodoChangeCommand
{
    public int Index { get; init; }

    protected override string? Change()
    {
        if (!TodoList.Delete(Index))
        {
            Console.WriteLine("Нет задачи с таким индексом.");
            return null;
        }

        return "Задача удалена.";
    }
}
