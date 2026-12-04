using System;

// CommandParser — статический класс-парсер команд (Лекция 7 «Наследование, интерфейсы»).
// Превращает введённую строку в объект команды, реализующей ICommand.
// Пока распознаёт help, profile и add: остальные команды вернут null, и их обработает старый диспетчер в Program (перенесём на следующих шагах).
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
}