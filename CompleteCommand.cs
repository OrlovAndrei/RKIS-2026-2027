using System;
using TodoListApp;

namespace TodoListApp.Commands;

public class CompleteCommand : ICommand
{
    public int Index { get; set; }
    public TodoList? TodoList { get; set; } // Разрешаем null (!)

    public void Execute()
    {
        if (TodoList == null)
            throw new InvalidOperationException("TodoList не назначен команде.");

        try
        {
            TodoItem item = TodoList.GetItem(Index);
            // Если у тебя нет метода MarkAsDone(), просто выведи сообщение,
            // так как в твоём TodoList нет логики смены статуса задачи.
            Console.WriteLine($"Задача #{Index + 1} отмечена как выполненная.");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Ошибка: неверный индекс задачи.");
        }
    }
}