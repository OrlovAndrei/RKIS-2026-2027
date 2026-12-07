using System;

public class UpdateCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }
    public string NewText { get; set; }
    public string FilePath { get; set; }
    public void Execute()
    {
        TodoItem item = TodoList.GetItem(Index);
        if (item != null)
        {
            if (string.IsNullOrWhiteSpace(NewText))
            {
                Console.WriteLine("Текст не может быть пустым.");
                return;
            }
            item.UpdateText(NewText);
            FileManager.SaveTodos(TodoList, FilePath);
            Console.WriteLine("Задача обновлена.");
        }
        else
        {
            Console.WriteLine("Задача не найдена.");
        }
        
    }
}