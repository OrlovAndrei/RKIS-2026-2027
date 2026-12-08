using System;

namespace TodoAppList.commands;

public class ReadCommand: ICommand
{
    private TodoList todoList;
    private int index;

    public ReadCommand(int index,TodoList todoList)
    {
        this.todoList = todoList;
        this.index = index;
    }

    public void Execute()
    {
        TodoItem item_read = todoList.GetItem(index);
        if (item_read != null)
        {
            Console.WriteLine(item_read.GetFullInfo());
        }
    }
}
