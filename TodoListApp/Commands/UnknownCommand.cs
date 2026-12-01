using System;

namespace TodoListApp.Commands;

/// <summary>
/// Заглушка для неизвестной команды.
/// </summary>
public class UnknownCommand : ICommand
{
    private const string Message = "Неизвестная команда. Введите help для списка команд.";

    public void Execute()
    {
        Console.WriteLine(Message);
    }

    public void Unexecute()
    {
        // Неизвестная команда ничего не изменяет.
    }
}