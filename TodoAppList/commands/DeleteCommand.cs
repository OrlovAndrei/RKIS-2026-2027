using System;

namespace TodoAppList.commands;

public class DeleteCommand: ICommand
{
    private int index;
    private TodoList todoList;

    public DeleteCommand(int index,TodoList todoList)
    {
        this.index = index;
        this.todoList = todoList;
    }

    public void Execute()
    {
        todoList.Delete(index);
        FileManager.SaveTodos(todoList,FileManager.data_dir);
    }



}
