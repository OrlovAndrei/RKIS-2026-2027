using System;
using System.ComponentModel.Design;

namespace TodoAppList;

static public class TodoList
{
    static private TodoItem[] TaskList = new TodoItem[2];
    static public int TaskAmount = 0;

    static private void IncreaseArray()
    {
        TodoItem[] TaskList_backup = new TodoItem[TaskList.Length];
        for(int i = 0;i< TaskList.Length; i++)
        {
            TaskList_backup[i] = TaskList[i];
        }
        TaskList = new TodoItem[TaskList.Length * 2];
        for(int i = 0;i< TaskList_backup.Length; i++)
        {
            TaskList[i] = TaskList_backup[i];
        }
    }

    static public void Add(TodoItem item)
    {
        if (TaskList.Length == TaskAmount)
        {
            IncreaseArray();
        }
        TaskList[TaskAmount] = item;
        TaskAmount++;
        Console.WriteLine($"Задача под номером {TaskAmount} добавлена!");
    }

    static public void Delete(int index)
    {
        if (index + 1 > TaskAmount || index < 0)
        {
            Console.WriteLine("Задача не найдена. Для просмотра введите view");
            return;
        }
        for(int i = index; i < TaskAmount - 1; i++)
        {
            TaskList[i] = TaskList[i+1];
        }
        TaskList[index] = null;

        TaskAmount--;
        Console.WriteLine($"Задача под номером {index+1} удалена!"); 
    }
    static public void View(bool showIndex,bool showDone,bool showDate)
    {
        
    }
    static public TodoItem GetItem(int index)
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
