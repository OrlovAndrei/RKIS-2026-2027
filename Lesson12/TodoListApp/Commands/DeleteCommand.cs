using System;

namespace TodoListApp.Commands
{
    public class DeleteCommand : ICommand
    {
        public int Index { get; set; }
        public bool WasExecuted { get; private set; }

        private TodoItem _deletedItem;

        public void Execute()
        {
            TodoItem item = AppInfo.Todos[Index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            _deletedItem = item;
            AppInfo.Todos.Delete(Index);
            WasExecuted = true;
            Console.WriteLine("Задача удалена");
        }

        public void Unexecute()
        {
            if (_deletedItem != null)
            {
                AppInfo.Todos.Insert(Index, _deletedItem);
                Console.WriteLine("Удаление задачи отменено");
            }
        }
    }
}
