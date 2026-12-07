using System;

namespace TodoListApp.Commands;

/// <summary>
/// Общая проверка индекса задачи для команд.
/// </summary>
internal static class CommandSupport
{
    public static TodoItem? GetItem(int index)
    {
        TodoList todos = AppInfo.Todos;

        if (todos.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return null;
        }

        if (index < 0 || index >= todos.Count)
        {
            Console.WriteLine($"Ошибка: индекс должен быть от 0 до {todos.Count - 1}.");
            return null;
        }

        return todos[index];
    }
}