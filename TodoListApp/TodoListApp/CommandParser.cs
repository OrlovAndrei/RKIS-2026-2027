using System;

// CommandParser — статический класс-парсер команд (Лекция 7 «Наследование, интерфейсы»).
// Превращает введённую строку в объект команды, реализующей ICommand.
// Пока распознаёт help, profile, add и view: остальные команды вернут null, и их обработает старый диспетчер в Program (перенесём на следующих шагах).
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