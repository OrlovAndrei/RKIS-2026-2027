using TodoListApp.Models;
namespace TodoListApp.Commands;
public interface ICommand { void Execute(); void Unexecute(); }
public abstract class CommandBase : ICommand
{
 protected TodoList? Before { get; private set; }
 protected void Capture() => Before = AppInfo.Todos.Clone();
 protected void Restore() { if (Before is null) return; AppInfo.Todos.ReplaceWith(Before); FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodosPath); }
 public abstract void Execute();
 public virtual void Unexecute() => Restore();
}
public sealed class AddCommand : CommandBase
{
 public string Text { get; }
 public AddCommand(string text) => Text = text;
 public override void Execute() { Capture(); AppInfo.Todos.Add(new TodoItem(Text)); FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodosPath); Console.WriteLine("Задача добавлена."); }
}
public sealed class DeleteCommand : CommandBase
{
 public int Index { get; }
 public DeleteCommand(int index) => Index = index;
 public override void Execute() { Capture(); AppInfo.Todos.Delete(Index); FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodosPath); Console.WriteLine("Задача удалена."); }
}
public sealed class UpdateCommand : CommandBase
{
 public int Index { get; } public string Text { get; }
 public UpdateCommand(int index, string text) { Index = index; Text = text; }
 public override void Execute() { Capture(); AppInfo.Todos.Update(Index, Text); FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodosPath); Console.WriteLine("Задача обновлена."); }
}
public sealed class StatusCommand : CommandBase
{
 public int Index { get; } public TodoStatus Status { get; }
 public StatusCommand(int index, TodoStatus status) { Index = index; Status = status; }
 public override void Execute() { Capture(); AppInfo.Todos.SetStatus(Index, Status); FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodosPath); Console.WriteLine("Статус изменён."); }
}
public sealed class ViewCommand : CommandBase
{
 private readonly bool showIndex, showStatus, showDate;
 public ViewCommand(bool i, bool s, bool d) { showIndex=i; showStatus=s; showDate=d; }
 public override void Execute()
 {
  if (AppInfo.Todos.Count == 0) { Console.WriteLine("Список задач пуст."); return; }
  var rows = AppInfo.Todos.Select((x,n) => new List<string> { n.ToString(), x.Text.Length <= 30 ? x.Text : x.Text[..30]+"...", x.Status.ToString(), x.LastUpdate.ToString("yyyy-MM-dd HH:mm") }).ToList();
  var selected = new List<int>(); if (showIndex) selected.Add(0); selected.Add(1); if (showStatus) selected.Add(2); if (showDate) selected.Add(3);
  string[] headers={"№","Задача","Статус","Изменено"};
  var widths=selected.Select(i=>Math.Max(headers[i].Length,rows.Max(r=>r[i].Length))).ToArray();
  Console.WriteLine(string.Join(" | ",selected.Select((c,i)=>headers[c].PadRight(widths[i]))));
  Console.WriteLine(string.Join("-+-",widths.Select(w=>new string('-',w))));
  foreach(var row in rows) Console.WriteLine(string.Join(" | ",selected.Select((c,i)=>row[c].PadRight(widths[i]))));
 }
 public override void Unexecute() { }
}
public sealed class ReadCommand : CommandBase
{
 private readonly int index; public ReadCommand(int i)=>index=i;
 public override void Execute()=>Console.WriteLine(AppInfo.Todos.GetItem(index).GetFullInfo());
 public override void Unexecute() { }
}
public sealed class ProfileCommand : CommandBase
{
 public override void Execute()=>Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
 public override void Unexecute() { }
}
public sealed class HelpCommand : CommandBase
{
 public override void Execute()=>Console.WriteLine("add \"текст\" | add -m; view [-i] [-s] [-d] [-a]; read <idx>; update <idx> \"текст\"; delete <idx>; status <idx> <notstarted|inprogress|completed|postponed|failed>; profile; undo; redo; help; exit");
 public override void Unexecute() { }
}
public sealed class UndoCommand : CommandBase
{
 public override void Execute() { if(AppInfo.UndoStack.Count==0){Console.WriteLine("Нечего отменять.");return;} var c=AppInfo.UndoStack.Pop(); c.Unexecute(); AppInfo.RedoStack.Push(c); Console.WriteLine("Команда отменена."); }
 public override void Unexecute() { }
}
public sealed class RedoCommand : CommandBase
{
 public override void Execute() { if(AppInfo.RedoStack.Count==0){Console.WriteLine("Нечего повторять.");return;} var c=AppInfo.RedoStack.Pop(); c.Execute(); AppInfo.UndoStack.Push(c); Console.WriteLine("Команда повторена."); }
 public override void Unexecute() { }
}
public sealed class ExitCommand : CommandBase
{
 public override void Execute()=>Environment.Exit(0);
 public override void Unexecute() { }
}