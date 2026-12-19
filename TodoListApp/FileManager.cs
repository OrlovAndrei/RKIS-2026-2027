using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
namespace TodoListApp;
public sealed class FileManager {
 private readonly string root;
 public FileManager(string? directory=null){root=directory??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TodoListApp");Directory.CreateDirectory(root);}
 private string ProfilesPath=>Path.Combine(root,"profiles.csv");
 private string TodosPath(Guid id)=>Path.Combine(root,$"todos_{id}.csv");
 public List<Profile> LoadProfiles(){
  var list=new List<Profile>();if(!File.Exists(ProfilesPath))return list;
  foreach(string line in File.ReadLines(ProfilesPath,Encoding.UTF8).Skip(1)){if(string.IsNullOrWhiteSpace(line))continue;try{var c=Csv.Parse(line);if(c.Count<6)continue;list.Add(new Profile{Id=Guid.Parse(c[0]),Login=c[1],Password=c[2],FirstName=c[3],LastName=c[4],BirthYear=int.Parse(c[5],CultureInfo.InvariantCulture)});}catch(FormatException){}}
  return list;
 }
 public void SaveProfiles(IEnumerable<Profile> profiles){var rows=new List<string>{"Id,Login,Password,FirstName,LastName,BirthYear"};rows.AddRange(profiles.Select(p=>Csv.Row(p.Id.ToString(),p.Login,p.Password,p.FirstName,p.LastName,p.BirthYear.ToString(CultureInfo.InvariantCulture))));File.WriteAllLines(ProfilesPath,rows,new UTF8Encoding(false));}
 public TodoList LoadTodos(Guid id){
  var list=new TodoList();string path=TodosPath(id);if(!File.Exists(path))return list;
  foreach(string line in File.ReadLines(path,Encoding.UTF8).Skip(1)){if(string.IsNullOrWhiteSpace(line))continue;try{var c=Csv.Parse(line);if(c.Count<6)continue;list.Add(new TodoItem{Id=Guid.Parse(c[0]),Title=c[1],Description=c[2],Status=Enum.Parse<TodoStatus>(c[3]),CreatedAt=DateTime.Parse(c[4],CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind),UpdatedAt=DateTime.Parse(c[5],CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind)});}catch(FormatException){}}
  return list;
 }
 public void SaveTodos(Guid id,TodoList todos){var rows=new List<string>{"Id,Title,Description,Status,CreatedAt,UpdatedAt"};rows.AddRange(todos.Select(t=>Csv.Row(t.Id.ToString(),t.Title,t.Description,t.Status.ToString(),t.CreatedAt.ToString("O",CultureInfo.InvariantCulture),t.UpdatedAt.ToString("O",CultureInfo.InvariantCulture))));File.WriteAllLines(TodosPath(id),rows,new UTF8Encoding(false));}
 public void Attach(TodoList list,Guid id){list.OnTodoAdded+=_=>SaveTodos(id,list);list.OnTodoDeleted+=_=>SaveTodos(id,list);list.OnTodoUpdated+=_=>SaveTodos(id,list);list.OnStatusChanged+=_=>SaveTodos(id,list);}
 public string DataDirectory=>root;
}
internal static class Csv {
 public static string Row(params string[] values)=>string.Join(",",values.Select(Escape));
 private static string Escape(string s)=>s.IndexOfAny(new[]{',','"','\r','\n'})>=0?"\""+s.Replace("\"","\"\"")+"\"":s;
 public static List<string> Parse(string line){var result=new List<string>();var field=new StringBuilder();bool quoted=false;for(int i=0;i<line.Length;i++){char ch=line[i];if(quoted){if(ch=='"'&&i+1<line.Length&&line[i+1]=='"'){field.Append('"');i++;}else if(ch=='"')quoted=false;else field.Append(ch);}else if(ch==','){result.Add(field.ToString());field.Clear();}else if(ch=='"'&&field.Length==0)quoted=true;else field.Append(ch);}result.Add(field.ToString());return result;}
}