using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Dynamic;

namespace TodoAppList;

 public class TodoList : IEnumerable<TodoItem>
{
    private List<TodoItem> TaskList = new List<TodoItem>();
    public int TaskAmount {get;private set;} = 0;

    public TodoItem this[int i]
    {
        get
        {
            if (i < 0 || i >= TaskList.Count) throw new ArgumentOutOfRangeException();
            return TaskList[i];
        }
        set
        {
            if (i < 0 || i >= TaskList.Count) throw new ArgumentOutOfRangeException();
            TaskList[i] = value;
        }
    }
    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach(TodoItem item in TaskList) yield return item;
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Add(TodoItem item)
    {
        TaskList.Add(item);
        TaskAmount++;
    }

    public void Delete(int index)
    {
        if (index + 1 > TaskAmount || index < 0)
        {
            Console.WriteLine("Задача не найдена. Для просмотра введите view");
            return;
        }
        TaskList.RemoveAt(index);
        TaskAmount--;
        Console.WriteLine($"Задача под номером {index+1} удалена!"); 
    }
    public void View(bool showIndex,bool showDone,bool showDate)
    {
        bool all = showDone && showDone && showDate;
        Console.Write("|");
        if (showIndex || all)  Console.Write($"{"Номер",-5}|");
        Console.Write($"{"Текст задачи",-33}|");
        if (showDone || all)  Console.Write($"{"Статус",-12}|");
        if (showDate || all)  Console.Write($"{"Дата изменения",-19}|");
        Console.Write("\n");
        
        int count = 1;
        foreach(TodoItem task in TaskList)
        {
            if (task != null && task.Text != ""){
                Console.Write("|");
                if (showIndex || all)  Console.Write($"{count,-5}|");
                if (task.Text.Length > 30) Console.Write($"{task.GetShortInfo(),-30}...|");
                else Console.Write($"{task.Text.Replace("\\n"," "),-33}|");
                if (showDone || all)  Console.Write($"{(task.IsDone ? "Выполнена": "Не выполнена"),-12}|");
                if (showDate || all)  Console.Write($"{task.LastUpdate,-19}|");
                Console.Write("\n");
                count++;
            }
        }
    }
    public TodoItem GetItem(int index)
    {
        if (index + 1 > TaskAmount || index < 0)
        {
            Console.WriteLine("Задача не найдена. Для просмотра задач введите view");
            return null;
        }
        if (TaskList[index] == null)
        {
            Console.WriteLine("Задача не найдена. Для просмотра задач введите view");
            return null;
        }
        return TaskList[index];

    }

    

}
