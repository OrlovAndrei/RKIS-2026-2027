
using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        private readonly string _arg;

        private TodoItem _item;
        private TodoStatus _oldStatus;
        private DateTime _oldLastUpdate;

        public bool WasSuccessful { get; private set; }

        public StatusCommand(string arg)
        {
            _arg = arg;
        }

        public void Execute()
        {
            WasSuccessful = false;

            string[] parts = _arg.Split(
                (char[])null,
                StringSplitOptions.RemoveEmptyEntries
            );

            if (parts.Length != 2)
            {
                Console.WriteLine(
                    "Использование: status <номер задачи> <статус>"
                );

                Console.WriteLine(
                    "Доступные статусы: notstarted, inprogress, completed, postponed, failed"
                );

                return;
            }

            if (!int.TryParse(parts[0], out int id) || id < 1)
            {
                Console.WriteLine("Некорректный номер задачи.");
                return;
            }

            if (!Enum.TryParse(
                parts[1],
                true,
                out TodoStatus status
            ) || !Enum.IsDefined(typeof(TodoStatus), status))
            {
                Console.WriteLine("Некорректный статус.");
                return;
            }

            _item = AppInfo.Todos.GetItem(id - 1);

            if (_item == null)
            {
                Console.WriteLine("Задача с таким номером не найдена.");
                return;
            }

            _oldStatus = _item.Status;
            _oldLastUpdate = _item.LastUpdate;

            bool success = AppInfo.Todos.SetStatus(id - 1, status);

            if (success)
            {
                WasSuccessful = true;
                Console.WriteLine("Статус задачи успешно изменён.");
            }
        }

        public void Unexecute()
        {
            if (_item == null)
                return;

            _item.Status = _oldStatus;
            _item.LastUpdate = _oldLastUpdate;

            AppInfo.Todos.SetStatus(
                GetItemIndex(_item),
                _oldStatus
            );

            Console.WriteLine("Изменение статуса отменено.");

            _item = null!;
        }

        private int GetItemIndex(TodoItem item)
        {
            for (int i = 0; i < AppInfo.Todos.Count; i++)
            {
                if (ReferenceEquals(AppInfo.Todos.GetItem(i), item))
                    return i;
            }

            return -1;
        }
    }
}
