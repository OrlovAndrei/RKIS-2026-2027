using System;

namespace TodoAppList.commands;

public class StatusCommand: ICommand
{
    private TodoList todoList;
    private int index;
    private TodoItem.TodoStatus new_status;

    public StatusCommand(TodoList todoList, int index, TodoItem.TodoStatus new_status)
    {
        this.todoList = todoList;
        this.index = index;
        this.new_status = new_status;
    }
    public void Execute()
    {
        TodoItem item = todoList.GetItem(index);
        if (item != null)
        {
            item.SetStatus(new_status);
            Console.WriteLine($"Статус для {index+1} задачи обновлён");
        }
    }
}
