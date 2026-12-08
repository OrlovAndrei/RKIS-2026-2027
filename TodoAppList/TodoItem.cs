using System;

namespace TodoAppList;

public class TodoItem
{
    public string Text {get;set;}

    //public bool IsDone {get;set;}
    public enum TodoStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Postponed,
        Failed
    }
    
    public DateTime LastUpdate {get;set;}

    public  TodoItem(string text,bool isdone = false,DateTime lastupdate = default(DateTime))
    {
        if (lastupdate == default(DateTime)) lastupdate = DateTime.Now;
        Text = text;
        IsDone = isdone;
        LastUpdate = lastupdate;
    }
    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
        
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }
    public string GetShortInfo()
    {
       return $"{this.Text.Replace("\\n"," ")[..30]}";
    }

    public string GetFullInfo()
    {
        return $"Статус задачи: {(this.IsDone ? "Выполнена": "Не выполнена")},Последнее изменение: {this.LastUpdate},Текст:\n{this.Text.Replace("\\n","\n")}";
    }
}
