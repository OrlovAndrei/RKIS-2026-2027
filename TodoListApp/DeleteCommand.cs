using System;

class DeleteCommand : ICommand
{
    public int Index { get; set; }
    public bool Succeeded { get; private set; }

    private TodoItem? deletedItem;

    public void Execute()
    {
        Succeeded = false;

        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        TodoItem? item = AppInfo.Todos.GetItem(Index);
        if (item != null && AppInfo.Todos.Delete(Index))
        {
            deletedItem = item;

            Succeeded = true;
            Console.WriteLine($"Задача \"{item.GetShortText()}\" успешно удалена!");
        }
        else
        {
            Console.WriteLine("Неверный номер задачи. Используйте: delete <номер>");
        }
    }

    public void Unexecute()
    {
        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        if (deletedItem != null)
        {
            AppInfo.Todos.Insert(Index, deletedItem);

            Console.WriteLine($"Возвращена удалённая задача \"{deletedItem.GetShortText()}\".");
        }
    }
}
