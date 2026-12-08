using System;

namespace TodoAppList.commands;

public class DoneCommand: ICommand
{
    private TodoList todoList;
    private int index;

    public DoneCommand(int index, TodoList todoList)
    {
        this.index = index;
        this.todoList = todoList;
    }

    public void Execute()
    {
        TodoItem item = todoList.GetItem(index);
        if (item != null)
        {
            item.MarkDone();
            Console.WriteLine($"Задача под номером {index +1} выполнена!");
            FileManager.SaveTodos(todoList,FileManager.data_dir);
        }
        
    }
}
