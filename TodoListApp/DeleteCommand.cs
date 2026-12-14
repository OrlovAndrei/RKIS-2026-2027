
using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        private readonly string _arg;

        private TodoItem _deletedItem;
        private int _deletedIndex = -1;

        public bool WasSuccessful { get; private set; }

        public DeleteCommand(string arg)
        {
            _arg = arg;
        }

        public void Execute()
        {
            WasSuccessful = false;

            string rawId = _arg;

            if (string.IsNullOrWhiteSpace(rawId))
            {
                Console.Write("Введите номер задачи (ID) для удаления: ");
                rawId = Console.ReadLine() ?? "";
            }

            if (!int.TryParse(rawId.Trim(), out int id))
            {
                Console.WriteLine("Некорректный номер.");
                return;
            }

            _deletedIndex = id - 1;
            _deletedItem = AppInfo.Todos.GetItem(_deletedIndex);

            if (_deletedItem == null)
            {
                Console.WriteLine("Задача с таким номером не найдена.");
                _deletedIndex = -1;
                return;
            }

            if (AppInfo.Todos.Delete(_deletedIndex))
            {
                FileManager.SaveTodos(
                    AppInfo.Todos,
                    FileManager.TodosFilePath
                );

                WasSuccessful = true;

                Console.WriteLine("Задача удалена.");
            }
            else
            {
                _deletedItem = null!;
                _deletedIndex = -1;

                Console.WriteLine("Задача с таким номером не найдена.");
            }
        }

        public void Unexecute()
        {
            if (_deletedItem == null || _deletedIndex < 0)
            {
                return;
            }

            TodoList restoredList = new TodoList();

            for (int i = 0; i < AppInfo.Todos.Count; i++)
            {
                if (i == _deletedIndex)
                {
                    restoredList.Add(_deletedItem);
                }

                restoredList.Add(AppInfo.Todos.GetItem(i));
            }

            if (_deletedIndex >= AppInfo.Todos.Count)
            {
                restoredList.Add(_deletedItem);
            }

            for (int i = AppInfo.Todos.Count - 1; i >= 0; i--)
            {
                AppInfo.Todos.Delete(i);
            }

            foreach (TodoItem item in restoredList)
            {
                AppInfo.Todos.Add(item);
            }

            FileManager.SaveTodos(
                AppInfo.Todos,
                FileManager.TodosFilePath
            );

            Console.WriteLine("Удаление задачи отменено.");

            _deletedItem = null!;
            _deletedIndex = -1;
        }
    }
}
