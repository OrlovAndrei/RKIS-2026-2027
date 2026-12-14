
using System;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        private readonly string _text;
        private TodoItem _addedItem;

        public bool WasSuccessful { get; private set; }

        public AddCommand(string text)
        {
            _text = text;
        }

        public void Execute()
        {
            WasSuccessful = false;

            string taskText = _text;

            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.Write("Введите текст задачи: ");
                taskText = Console.ReadLine() ?? "";
            }

            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            _addedItem = new TodoItem(taskText.Trim());
            AppInfo.Todos.Add(_addedItem);

            FileManager.SaveTodos(
                AppInfo.Todos,
                FileManager.GetTodosFilePath(AppInfo.CurrentProfileId)
            );

            WasSuccessful = true;
            Console.WriteLine("Задача добавлена.");
        }

        public void Unexecute()
        {
            if (_addedItem == null)
                return;

            int index = 0;

            foreach (TodoItem item in AppInfo.Todos)
            {
                if (ReferenceEquals(item, _addedItem))
                {
                    AppInfo.Todos.Delete(index);

                    FileManager.SaveTodos(
                        AppInfo.Todos,
                        FileManager.GetTodosFilePath(AppInfo.CurrentProfileId)
                    );

                    Console.WriteLine("Добавление задачи отменено.");
                    _addedItem = null!;
                    return;
                }

                index++;
            }
        }
    }
}
