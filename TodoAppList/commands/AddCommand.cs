using System;

namespace TodoAppList.commands;

public class AddCommand: ICommand
{

    private bool multiline;
    private string text;

    private TodoList TaskList;

    public AddCommand(string text, bool multiline,TodoList TaskList)
    {
        this.multiline = multiline; 
        this.text = text;
        this.TaskList = TaskList;
    }
    public void Execute()
    {
        TaskList.Add(new TodoItem(text));
        Console.WriteLine($"Задача под номером {TaskList.TaskAmount} добавлена!");
        FileManager.SaveTodos(TaskList,FileManager.data_dir);
    }
}
