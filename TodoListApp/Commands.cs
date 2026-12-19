using System;
namespace TodoListApp;
public interface ICommand {string Name{get;} void Execute(); void Unexecute();}
public sealed class AddCommand:ICommand {
 private readonly TodoList list;private readonly TodoItem item;
 public AddCommand(TodoList l,string title,string description){list=l;item=new TodoItem{Title=title,Description=description};}
 public string Name=>"add";public void Execute()=>list.Add(item);public void Unexecute()=>list.Delete(item.Id,out _);
}
public sealed class DeleteCommand:ICommand {
 private readonly TodoList list;private readonly int number;private TodoItem? removed;
 public DeleteCommand(TodoList l,int n){list=l;number=n;}public string Name=>"delete";
 public void Execute(){var item=list.FindByNumber(number);if(item==null||!list.Delete(item.Id,out removed))throw new InvalidOperationException("Задача не найдена.");}
 public void Unexecute(){if(removed!=null)list.Add(removed);}
}
public sealed class UpdateCommand:ICommand {
 private readonly TodoList list;private readonly int number;private readonly string title,description;private TodoItem? before;
 public UpdateCommand(TodoList l,int n,string t,string d){list=l;number=n;title=t;description=d;}public string Name=>"update";
 public void Execute(){var item=list.FindByNumber(number);if(item==null||!list.Update(item.Id,title,description,out before))throw new InvalidOperationException("Задача не найдена.");}
 public void Unexecute(){if(before!=null)list.Update(before.Id,before.Title,before.Description,out _);}
}
public sealed class StatusCommand:ICommand {
 private readonly TodoList list;private readonly int number;private readonly TodoStatus status;private TodoStatus previous;private Guid id;
 public StatusCommand(TodoList l,int n,TodoStatus s){list=l;number=n;status=s;}public string Name=>"status";
 public void Execute(){var item=list.FindByNumber(number);if(item==null)throw new InvalidOperationException("Задача не найдена.");id=item.Id;if(!list.SetStatus(id,status,out previous))throw new InvalidOperationException("Не удалось изменить статус.");}
 public void Unexecute()=>list.SetStatus(id,previous,out _);
}
public sealed class DelegateCommand:ICommand {
 private readonly Action execute,undo;public DelegateCommand(string n,Action e,Action? u=null){Name=n;execute=e;undo=u??(()=>{});}
 public string Name{get;}public void Execute()=>execute();public void Unexecute()=>undo();
}