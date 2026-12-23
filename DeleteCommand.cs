using System;
using TodoListApp;

namespace TodoListApp.Commands;

public class DeleteCommand : ICommand
{
    public int Index { get; set; }
    public TodoList? TodoList { get; set; } // Разрешаем null (!)

    public void Execute()
    {
        if (TodoList == null)
            throw new InvalidOperationException("TodoList не назначен команде.");

        try
        {
            TodoList.Delete(Index);
            Console.WriteLine($"Задача #{Index + 1} удалена.");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Ошибка: неверный индекс задачи.");
        }
    }
}