using TodoListApp.Models;
using TodoListApp.Commands;
namespace TodoListApp;
public static class AppInfo
{
 public static TodoList Todos { get; set; } = new();
 public static Profile CurrentProfile { get; set; } = new("Даниил", "Гуляев", 2007);
 public static Stack<ICommand> UndoStack { get; } = new();
 public static Stack<ICommand> RedoStack { get; } = new();
 public static string DataDirectory { get; set; } = Path.Combine(AppContext.BaseDirectory, "data");
 public static string ProfilePath => Path.Combine(DataDirectory, "profile.txt");
 public static string TodosPath => Path.Combine(DataDirectory, "todo.csv");
}