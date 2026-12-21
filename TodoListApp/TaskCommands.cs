using System;

public class ReadCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; } // Номер задачи для пользователя (с 1).

    public void Execute()
    {
        // TodoList.GetItem бросает исключение при неверном индексе, поэтому проверяем диапазон заранее
        if (Index < 1 || Index > TodoList.Count)
        {
            Console.WriteLine("Задачи с таким номером нет");
            return;
        }

        TodoItem item = TodoList.GetItem(Index - 1);
        Console.WriteLine("Задача №" + Index);
        Console.WriteLine(item.GetFullInfo());
    }
}

public class DoneCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }

    public void Execute()
    {
        if (Index < 1 || Index > TodoList.Count)
        {
            Console.WriteLine("Задачи с таким номером нет");
            return;
        }

        TodoList.GetItem(Index - 1).MarkDone();
        Console.WriteLine("Задача выполнена");
    }
}

public class DeleteCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }

    public void Execute()
    {
        // TodoList.Delete возвращает void (и бросает исключение при неверном индексе), а не bool
        if (Index < 1 || Index > TodoList.Count)
        {
            Console.WriteLine("Задачи с таким номером нет");
            return;
        }

        TodoList.Delete(Index - 1);
        Console.WriteLine("Задача удалена");
    }
}

public class UpdateCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public string Text { get; set; } = "";

    public void Execute()
    {
        if (Index < 1 || Index > TodoList.Count)
        {
            Console.WriteLine("Задачи с таким номером нет");
            return;
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            Console.WriteLine("Текст задачи не может быть пустым");
            return;
        }

        TodoList.GetItem(Index - 1).UpdateText(Text);
        Console.WriteLine("Задача изменена");
    }
}
