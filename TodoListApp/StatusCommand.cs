using System;


public class StatusCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }
    public TodoStatus NewStatus { get; set; }
    public string FilePath { get; set; }

   
    public void Execute()
    {
        TodoItem item = TodoList.GetItem(Index);
        if (item != null)
        {
            item.SetStatus(NewStatus);
            Console.WriteLine($"Статус задачи изменен на: {NewStatus}");
            FileManager.SaveTodos(TodoList, FilePath);
        }
        else
        {
            Console.WriteLine("Задача не найдена.");
        }
    }
} 