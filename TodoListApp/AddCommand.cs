using System;
using System.Collections.Generic;

public class AddCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public string Text { get; set; }
    public bool IsMultiline { get; set; }
    public string FilePath { get; set; }
    public void Execute()
    {
        if (IsMultiline)
        {
            Console.WriteLine("Многострочный режим. Вводите строки, для завершения введите !end");
            List<string> lines = new List<string>();
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine();
                if (line == "!end") break;
                if (!string.IsNullOrWhiteSpace(line)) lines.Add(line);
            }

            if (lines.Count == 0)
            {
                Console.WriteLine("Ошибка: задача не может быть пустой.");
                return;
            }
            Text = "\n" + string.Join("\n", lines) + "\n";
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            Console.WriteLine("Ошибка: укажите текст задачи.");
            return;
        }

        TodoList.Add(new TodoItem(Text));
        Console.WriteLine("Задача добавлена.");
        FileManager.SaveTodos(TodoList, FilePath);
    }
}