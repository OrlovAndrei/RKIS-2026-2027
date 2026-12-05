using System;

// CommandParser — статический класс-парсер команд (Лекция 7 «Наследование, интерфейсы»).
// Распознаёт все команды приложения: help, profile, add, view, done, update, delete и read.
// Если команда незнакома, возвращает null — Program напечатает «Неизвестная команда».
static class CommandParser
{
    public static ICommand? Parse(string inputString, TodoList todoList, Profile profile)
    {
        string command = inputString.Trim();

        if (command == "help")
            return new HelpCommand();

        if (command == "profile")
            return new ProfileCommand(profile);

        // Команда add встречается в двух видах: многострочном и обычном.
        // Более конкретный вариант проверяем ПЕРЕД общим (правило диспетчера).
        if (command == "add --multiline" || command == "add -m")
            return new AddCommand(todoList) { Multiline = true };

        if (command == "add" || command.StartsWith("add "))
            return new AddCommand(todoList) { Text = GetAddText(command) };

        if (command == "view" || command.StartsWith("view "))
            return GetViewCommand(command, todoList);

        if (command == "done" || command.StartsWith("done "))
            return new DoneCommand(todoList) { Index = GetTaskNumber(command) };

        if (command == "update" || command.StartsWith("update "))
            return GetUpdateCommand(command, todoList);

        if (command == "delete" || command.StartsWith("delete "))
            return new DeleteCommand(todoList) { Index = GetTaskNumber(command) };

        if (command == "read" || command.StartsWith("read "))
            return new ReadCommand(todoList) { Index = GetTaskNumber(command) };

        // Команда не распознана парсером — возвращаем null
        return null;
    }

    // Вырезает текст задачи из строки add: всё после слова add, без кавычек
    private static string GetAddText(string command)
    {
        // parts[0] — слово add, parts[1] — весь остальной текст задачи
        string[] parts = command.Split(' ', 2);

        return parts.Length > 1 ? parts[1].Trim().Trim('"') : "";
    }

    // Разбирает номер задачи из команды вида "done 3", "delete 2".
    // Вернёт -1, если номера нет или это не число
    private static int GetTaskNumber(string command)
    {
        // parts[0] — слово команды, parts[1] — номер задачи
        string[] parts = command.Split(' ');

        if (parts.Length < 2)
            return -1;

        if (int.TryParse(parts[1], out int number))
            return number;

        return -1;
    }

    // Разбирает команду update: номер задачи и новый текст
    private static ICommand GetUpdateCommand(string command, TodoList todoList)
    {
        // parts[0] — слово update, parts[1] — номер, parts[2] — весь новый текст
        string[] parts = command.Split(' ', 3);

        UpdateCommand updateCommand = new UpdateCommand(todoList);

        // Нет номера или текста — возвращаем команду с пустыми полями,
        // а использование она сама покажет в Execute
        if (parts.Length < 3)
            return updateCommand;

        if (int.TryParse(parts[1], out int number))
            updateCommand.Index = number;

        updateCommand.NewText = parts[2].Trim().Trim('"');

        return updateCommand;
    }

    // Разбирает флаги команды view и собирает ViewCommand
    private static ICommand GetViewCommand(string command, TodoList todoList)
    {
        ViewCommand viewCommand = new ViewCommand(todoList);

        // parts[0] — слово view, дальше — флаги
        string[] parts = command.Split(' ');

        for (int i = 1; i < parts.Length; i++)
        {
            string flag = parts[i];

            // Длинные флаги
            if (flag == "--index")
                viewCommand.ShowIndex = true;
            else if (flag == "--status")
                viewCommand.ShowStatus = true;
            else if (flag == "--update-date")
                viewCommand.ShowDate = true;
            else if (flag == "--all")
            {
                viewCommand.ShowIndex = true;
                viewCommand.ShowStatus = true;
                viewCommand.ShowDate = true;
            }
            // Короткие флаги и их комбинации
            else if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 1)
            {
                foreach (char c in flag.Substring(1))
                {
                    if (c == 'i')
                        viewCommand.ShowIndex = true;
                    else if (c == 's')
                        viewCommand.ShowStatus = true;
                    else if (c == 'd')
                        viewCommand.ShowDate = true;
                    else if (c == 'a')
                    {
                        viewCommand.ShowIndex = true;
                        viewCommand.ShowStatus = true;
                        viewCommand.ShowDate = true;
                    }
                    else
                        Console.WriteLine($"Неизвестный короткий флаг -{c} (проигнорирован)");
                }
            }
            else
            {
                Console.WriteLine($"Неизвестный флаг: {flag} (проигнорирован)");
            }
        }

        return viewCommand;
    }
}