using System.Text;

namespace TodoListApp.Commands;

public sealed class AddCommand : ICommand
{
    public TodoList TodoList { get; }

    public string Text { get; }

    public bool IsMultiline { get; }

    public AddCommand(TodoList todoList, string text, bool isMultiline)
    {
        TodoList = todoList;
        Text = text;
        IsMultiline = isMultiline;
    }

    public void Execute()
    {
        string taskText = Text;
        if (IsMultiline)
        {
            Console.WriteLine("Вводите строки задачи. Для завершения введите !end.");
            StringBuilder taskBuilder = new();
            bool hasLines = false;

            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line is null)
                {
                    Console.WriteLine("Ввод завершён до !end. Задача не добавлена.");
                    return;
                }

                if (line == "!end")
                    break;

                if (hasLines)
                    taskBuilder.Append('\n');

                taskBuilder.Append(line);
                hasLines = true;
            }

            taskText = taskBuilder.ToString();
        }

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Текст задачи не может быть пустым.");
            return;
        }

        TodoList.Add(new TodoItem(taskText));
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine($"Добавлена задача: {taskText}");
    }
}
