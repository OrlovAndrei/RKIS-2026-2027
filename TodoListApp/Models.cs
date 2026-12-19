using System;
using System.Collections;
using System.Collections.Generic;
namespace TodoListApp;
public enum TodoStatus { NotStarted, InProgress, Completed, Postponed, Failed }
public sealed class TodoItem {
 public Guid Id {get;set;}=Guid.NewGuid(); public string Title {get;set;}=""; public string Description {get;set;}="";
 public TodoStatus Status {get;set;}=TodoStatus.NotStarted; public DateTime CreatedAt {get;set;}=DateTime.Now; public DateTime UpdatedAt {get;set;}=DateTime.Now;
 public TodoItem Clone()=>new(){Id=Id,Title=Title,Description=Description,Status=Status,CreatedAt=CreatedAt,UpdatedAt=UpdatedAt};
}
public sealed class Profile {
 public Guid Id {get;set;}=Guid.NewGuid(); public string Login {get;set;}=""; public string Password {get;set;}="";
 public string FirstName {get;set;}=""; public string LastName {get;set;}=""; public int BirthYear {get;set;}
 public override string ToString()=>$"{FirstName} {LastName} (@{Login}), возраст: {DateTime.Today.Year-BirthYear}";
}
public sealed class TodoList : IEnumerable<TodoItem> {
 private readonly List<TodoItem> items=new();
 public event Action<TodoItem>? OnTodoAdded,OnTodoDeleted,OnTodoUpdated,OnStatusChanged;
 public int Count=>items.Count; public TodoItem this[int index]=>items[index];
 public void Add(TodoItem item){items.Add(item);OnTodoAdded?.Invoke(item);}
 public bool Delete(Guid id,out TodoItem? removed){int i=items.FindIndex(x=>x.Id==id);if(i<0){removed=null;return false;}removed=items[i];items.RemoveAt(i);OnTodoDeleted?.Invoke(removed);return true;}
 public bool Update(Guid id,string title,string description,out TodoItem? before){var item=items.Find(x=>x.Id==id);before=item?.Clone();if(item==null)return false;item.Title=title;item.Description=description;item.UpdatedAt=DateTime.Now;OnTodoUpdated?.Invoke(item);return true;}
 public bool SetStatus(Guid id,TodoStatus status,out TodoStatus previous){var item=items.Find(x=>x.Id==id);previous=item?.Status??TodoStatus.NotStarted;if(item==null)return false;item.Status=status;item.UpdatedAt=DateTime.Now;OnStatusChanged?.Invoke(item);return true;}
 public TodoItem? FindByNumber(int n)=>n>=1&&n<=items.Count?items[n-1]:null;
 public int NumberOf(Guid id)=>items.FindIndex(x=>x.Id==id)+1;
 public IEnumerator<TodoItem> GetEnumerator(){foreach(var item in items)yield return item;}
 IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}