using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        private readonly TodoList _todoList;
        private readonly string _arg;

        public DeleteCommand(TodoList todoList, string arg)
        {
            _todoList = todoList;
            _arg = arg;
        }

        public void Execute()
        {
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

            if (_todoList.Delete(id - 1))
            {
                FileManager.SaveTodos(_todoList, FileManager.TodosFilePath);
                Console.WriteLine("Задача удалена.");
            }
            else
            {
                Console.WriteLine("Задача с таким номером не найдена.");
            }
        }
    }
}