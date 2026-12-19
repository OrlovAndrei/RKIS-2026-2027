using TodoListApp.Commands;
using TodoListApp.Models;
namespace TodoListApp;
public static class CommandParser
{
 public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
 {
  AppInfo.Todos = todoList;
  AppInfo.CurrentProfile = profile;
  return Parse(inputString);
 }

 public static ICommand Parse(string inputString)
 {
  if(string.IsNullOrWhiteSpace(inputString)) return new HelpCommand();
  var split=inputString.Trim().Split(' ',2,StringSplitOptions.RemoveEmptyEntries);
  var name=split[0].ToLowerInvariant(); var args=split.Length>1?split[1].Trim():string.Empty;
  switch(name)
  {
   case "help": return new HelpCommand(); case "profile": return new ProfileCommand(); case "exit": return new ExitCommand();
   case "undo": return new UndoCommand(); case "redo": return new RedoCommand();
   case "add":
    if(args.Contains("--multiline",StringComparison.OrdinalIgnoreCase)||args.Split(' ').Contains("-m"))
    {
     Console.WriteLine("Введите строки задачи. Для завершения введите !end:");
     var lines=new List<string>(); string? line;
     while((line=Console.ReadLine()) is not null && line!="!end") lines.Add(line);
     var text=string.Join(Environment.NewLine,lines).Trim(); if(text.Length==0) throw new FormatException("Текст задачи не может быть пустым.");
     return new AddCommand(text);
    }
    return new AddCommand(Unquote(args));
   case "view":
    var all=Flag(args,"--all","-a"); return new ViewCommand(all||Flag(args,"--index","-i"),all||Flag(args,"--status","-s"),all||Flag(args,"--update-date","-d"));
   case "read": return new ReadCommand(Index(args)); case "delete": return new DeleteCommand(Index(args));
   case "update":
    var update=args.Split(' ',2,StringSplitOptions.RemoveEmptyEntries);
    if(update.Length!=2) throw new FormatException("Формат: update <idx> \"новый текст\"");
    return new UpdateCommand(Index(update[0]),Unquote(update[1]));
   case "status":
    var statusParts=args.Split(' ',StringSplitOptions.RemoveEmptyEntries);
    if(statusParts.Length!=2||!Enum.TryParse<TodoStatus>(NormalizeStatus(statusParts.ElementAtOrDefault(1)??""),true,out var status)) throw new FormatException("Формат: status <idx> <status>");
    return new StatusCommand(Index(statusParts[0]),status);
   default: throw new FormatException($"Неизвестная команда: {name}. Введите help.");
  }
 }
 private static int Index(string s)=>int.TryParse(s,out var n)&&n>=0?n:throw new FormatException("Индекс должен быть неотрицательным целым числом.");
 private static bool Flag(string a,string l,string s)=>a.Contains(l,StringComparison.OrdinalIgnoreCase)||a.Contains(s,StringComparison.OrdinalIgnoreCase);
 private static string NormalizeStatus(string s)=>s.ToLowerInvariant() switch{"notstarted"=>"NotStarted","inprogress"=>"InProgress","completed"=>"Completed","postponed"=>"Postponed","failed"=>"Failed",_=>s};
 private static string Unquote(string s){s=s.Trim();return s.Length>=2&&s[0]=='"'&&s[^1]=='"'?s[1..^1].Replace("\"\"", "\"").Replace("\\n",Environment.NewLine):s;}
}