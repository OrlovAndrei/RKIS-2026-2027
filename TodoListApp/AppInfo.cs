using System;
using System.Collections.Generic;
using System.IO;
using TodoListApp.Commands;

namespace TodoListApp;

/// <summary>
/// Общее состояние приложения, доступное всем командам.
/// </summary>
public static class AppInfo
{
    public static List<Profile> Profiles { get; } = new();

    public static Guid? CurrentProfileId { get; set; }

    public static Profile? CurrentProfile { get; set; }

    public static Dictionary<Guid, TodoList> TodosByProfile { get; } = new();

    public static Stack<ICommand> UndoStack { get; } = new();

    public static Stack<ICommand> RedoStack { get; } = new();

    public static TodoList Todos
    {
        get
        {
            if (CurrentProfileId is null)
            {
                throw new InvalidOperationException("Профиль не выбран.");
            }

            if (!TodosByProfile.TryGetValue(CurrentProfileId.Value, out TodoList? todos))
            {
                todos = new TodoList();
                TodosByProfile[CurrentProfileId.Value] = todos;
            }

            return todos;
        }
    }

    public static void SetCurrentProfile(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        CurrentProfileId = profile.Id;
        CurrentProfile = profile;

        UndoStack.Clear();
        RedoStack.Clear();

        string todoFilePath = DataPaths.GetTodoFilePath(profile.Id);

        if (!File.Exists(todoFilePath))
        {
            File.WriteAllText(todoFilePath, string.Empty);
        }

        TodosByProfile[profile.Id] = FileManager.LoadTodos(todoFilePath);
    }

    public static void ClearCurrentProfile()
    {
        CurrentProfileId = null;
        CurrentProfile = null;

        UndoStack.Clear();
        RedoStack.Clear();
    }

    public static void SaveCurrentTodos()
    {
        if (CurrentProfileId is null)
        {
            return;
        }

        FileManager.SaveTodos(Todos, DataPaths.GetTodoFilePath(CurrentProfileId.Value));
    }
}