using System;

namespace TodoAppList;

public class TodoItem
{
    public string Text {get;set;}

    
    public enum TodoStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Postponed,
        Failed
    }
    public TodoStatus status {get;set;}
    
    public DateTime LastUpdate {get;set;}

    public  TodoItem(string text,TodoStatus status = TodoStatus.NotStarted,DateTime lastupdate = default(DateTime))
    {
        if (lastupdate == default(DateTime)) lastupdate = DateTime.Now;
        Text = text;
        this.status = status;
        LastUpdate = lastupdate;
    }
    public void SetStatus(TodoStatus status)
    {
        this.status = status;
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
        return $"Статус задачи: {this.status},Последнее изменение: {this.LastUpdate},Текст:\n{this.Text.Replace("\\n","\n")}";
    }
}
