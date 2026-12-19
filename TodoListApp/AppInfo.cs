using System.Collections.Generic;
namespace TodoListApp;
public static class AppInfo {
 public const string Name="TodoListApp",Version="1.0.0";
 public static TodoList Todos {get;set;}=new(); public static Profile? CurrentProfile {get;set;}
 public static Stack<ICommand> UndoStack {get;}=new(); public static Stack<ICommand> RedoStack {get;}=new();
}