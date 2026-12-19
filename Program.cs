using TodoListApp;
using TodoListApp.Commands;
using TodoListApp.Models;
Console.OutputEncoding=System.Text.Encoding.UTF8;
FileManager.EnsureDataDirectory(AppInfo.DataDirectory);
if(File.Exists(AppInfo.ProfilePath))
{
 try{AppInfo.CurrentProfile=FileManager.LoadProfile(AppInfo.ProfilePath);}
 catch(Exception ex){Console.WriteLine($"Не удалось загрузить профиль: {ex.Message}");}
}
else
{
 Console.WriteLine("Первый запуск. Создание профиля.");
 Console.Write("Имя: "); var first=Console.ReadLine();
 Console.Write("Фамилия: "); var last=Console.ReadLine();
 Console.Write("Год рождения: "); var yearText=Console.ReadLine();
 if(!string.IsNullOrWhiteSpace(first)&&!string.IsNullOrWhiteSpace(last)&&int.TryParse(yearText,out var year))
 { try{AppInfo.CurrentProfile=new Profile(first,last,year);}catch(ArgumentException ex){Console.WriteLine($"{ex.Message} Используется профиль по умолчанию.");} }
 else Console.WriteLine("Некорректные данные. Используется профиль по умолчанию.");
 FileManager.SaveProfile(AppInfo.CurrentProfile,AppInfo.ProfilePath);
}
if(!File.Exists(AppInfo.TodosPath)) File.WriteAllText(AppInfo.TodosPath,string.Empty);
AppInfo.Todos=FileManager.LoadTodos(AppInfo.TodosPath);
Console.WriteLine($"TodoList — {AppInfo.CurrentProfile.GetInfo()}");
Console.WriteLine("Введите help для списка команд.");
while(true)
{
 Console.Write("> "); var input=Console.ReadLine(); if(input is null) break;
 try
 {
  var command=CommandParser.Parse(input);
  if(command is UndoCommand or RedoCommand or HelpCommand or ProfileCommand or ReadCommand or ViewCommand or ExitCommand){command.Execute();continue;}
  command.Execute(); AppInfo.UndoStack.Push(command); AppInfo.RedoStack.Clear();
 }
 catch(Exception ex) when(ex is ArgumentException or FormatException or IOException or InvalidOperationException){Console.WriteLine($"Ошибка: {ex.Message}");}
}
FileManager.SaveTodos(AppInfo.Todos,AppInfo.TodosPath);
FileManager.SaveProfile(AppInfo.CurrentProfile,AppInfo.ProfilePath);