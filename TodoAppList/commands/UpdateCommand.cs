using System;

namespace TodoAppList.commands;

public class UpdateCommand: ICommand
{
    private TodoList todoList;
    private int index;
    private string new_text;

    public UpdateCommand(int index,string new_text, TodoList todoList)
    {
        this.index = index;
        this.new_text = new_text;
        this.todoList = todoList;
    }

    public void Execute()
    {
        TodoItem item_update = todoList.GetItem(index);
        if (item_update != null)
        {
            item_update.UpdateText(new_text);
            Console.WriteLine($"Задача под номером {index + 1} обновлена!");
            FileManager.SaveTodos(todoList,FileManager.data_dir);
        }
    }
}
