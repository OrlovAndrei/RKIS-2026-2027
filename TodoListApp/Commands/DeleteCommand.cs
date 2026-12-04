using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        private TodoItem _deletedItem;

        public int Index { get; set; }

        public void Execute()
        {
            if (AppInfo.Todos == null)
                return;

            _deletedItem = AppInfo.Todos.GetItem(Index);
            if (_deletedItem == null || !AppInfo.Todos.Delete(Index))
            {
                _deletedItem = null;
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            Console.WriteLine($"Задача {Index} удалена.");
        }

        public void Unexecute()
        {
            if (AppInfo.Todos == null || _deletedItem == null)
                return;

            if (AppInfo.Todos.Insert(Index, _deletedItem))
            {
                Console.WriteLine($"Восстановлена удалённая задача #{Index}: {_deletedItem.Text}");
            }
        }
    }
}
