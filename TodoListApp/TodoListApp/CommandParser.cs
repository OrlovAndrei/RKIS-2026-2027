using System;

// CommandParser — статический класс-парсер команд (Лекция 7 «Наследование, интерфейсы»).
// Превращает введённую строку в объект команды, реализующей ICommand
static class CommandParser
{
    public static ICommand? Parse(string inputString, TodoList todoList, Profile profile)
    {
        string command = inputString.Trim();

        if (command == "help")
            return new HelpCommand();

        if (command == "profile")
            return new ProfileCommand(profile);

        // Команда не распознана парсером — возвращаем null
        return null;
    }
}