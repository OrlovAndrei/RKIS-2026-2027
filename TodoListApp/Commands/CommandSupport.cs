using System;

namespace TodoListApp.Commands;

/// <summary>
/// Общая проверка индекса задачи для команд.
/// </summary>
internal static class CommandSupport
{
    public static TodoItem? GetItem(TodoList todoList, int index)
    {
        if (todoList.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return null;
        }

        if (index < 0 || index >= todoList.Count)
        {
            Console.WriteLine($"Ошибка: индекс должен быть от 0 до {todoList.Count - 1}.");
            return null;
        }

        return todoList.GetItem(index);
    }
}