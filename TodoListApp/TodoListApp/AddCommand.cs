using System;

// AddCommand — команда add (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и добавляет задачу в список.
// Флаг --multiline оформлен как свойство bool, текст задачи — как свойство string.
class AddCommand : ICommand
{
    private const string EndMarker = "!end"; // признак конца многострочного ввода

    // Список задач, с которым работает команда
    public TodoList TodoList { get; }

    // Текст задачи из однострочной команды add
    public string Text { get; set; } = "";

    // Флаг многострочного режима (add --multiline / add -m)
    public bool Multiline { get; set; }

    public AddCommand(TodoList todoList)
    {
        TodoList = todoList;
    }

    public void Execute()
    {
        if (Multiline)
            ExecuteMultiline();
        else
            ExecuteSingleLine();
    }

    // Однострочный режим: add "текст задачи"
    private void ExecuteSingleLine()
    {
        if (Text == "")
        {
            Console.WriteLine("Использование: add \"текст задачи\"");
            return;
        }

        // Задача — объект (в конструкторе TodoItem)
        TodoList.Add(new TodoItem(Text));

        Console.WriteLine($"Задача добавлена: {Text}");
   
        // После изменения списка сохраняем задачи в файл (Лекция 8)
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
    }

    // Многострочный режим: add --multiline (или add -m)
    private void ExecuteMultiline()
    {
        Console.WriteLine("Многострочный режим: вводите строки задачи. Для завершения введите !end");

        string result = "";

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line == null || line.Trim() == EndMarker)
                break;

            // Перед каждой новой строкой добавляем перевод строки \n
            // (кроме самой первой — она идёт без разделителя).
            if (result != "")
                result += "\n";

            result += line;
        }

        if (result == "")
        {
            Console.WriteLine("Задача не добавлена: текст пустой.");
            return;
        }

        // Многострочный текст хранится в TodoItem
        TodoList.Add(new TodoItem(result));

        Console.WriteLine($"Задача добавлена: {result}");
    }
}