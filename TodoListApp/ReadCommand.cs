using System;

class ReadCommand : ICommand
{
    public int Index { get; set; }

    public void Execute()
    {
        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        TodoItem? item = AppInfo.Todos.GetItem(Index);
        if (item != null)
        {
            Console.WriteLine($"Задача {Index + 1}:");
            Console.WriteLine(item.GetFullInfo());
        }
        else
        {
            Console.WriteLine("Неверный номер задачи. Используйте: read <номер>");
        }
    }

    public void Unexecute()
    {
    }
}
