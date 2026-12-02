using System;
using System.ComponentModel.Design;

namespace TodoAppList;

static public class TodoList
{
    static private string[] TaskList = new string[2];
    static public int TaskAmount = 0;

    static private void IncreaseArray()
    {
        string[] TaskList_backup = new string[TaskList.Length];
        for(int i = 0;i< TaskList.Length; i++)
        {
            TaskList_backup[i] = TaskList[i];
        }
        TaskList = new string[TaskList.Length * 2];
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
    }

    static void Delete(int index)
    {
        
    }
    static void View(bool showIndex,bool showDone,bool showDate)
    {
        
    }
    static TodoItem GetItem(int index)
    {
        
    }

    

}
