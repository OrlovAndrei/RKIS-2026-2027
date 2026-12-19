using TodoListApp.Commands;
using TodoListApp.Models;

namespace TodoListApp.Services;

public static class AppInfo
{
    public static List<Profile> Profiles { get; set; } = new();
    public static Guid? CurrentProfileId { get; set; }
    public static Dictionary<Guid, TodoList> TodosByProfile { get; } = new();
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static Profile CurrentProfile =>
        Profiles.First(profile => profile.Id == CurrentProfileId);

    public static TodoList CurrentTodos =>
        CurrentProfileId is Guid id && TodosByProfile.TryGetValue(id, out TodoList? todos)
            ? todos
            : throw new InvalidOperationException("Сначала войдите в профиль.");
}
