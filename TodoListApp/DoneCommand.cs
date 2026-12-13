using System;

namespace TodoListApp
{
    public class DoneCommand : ICommand
    {
        private readonly TodoList _todoList;
        private readonly string _arg;

        public DoneCommand(TodoList todoList, string arg)
        {
            _todoList = todoList;
            _arg = arg;
        }

        public void Execute()
        {
            string rawId = _arg;
            if (string.IsNullOrWhiteSpace(rawId))
            {
                Console.Write("Введите номер задачи (ID): ");
                rawId = Console.ReadLine() ?? "";
            }

            if (!int.TryParse(rawId.Trim(), out int id))
            {
                Console.WriteLine("Некорректный номер.");
                return;
            }

            TodoItem item = _todoList.GetItem(id - 1);
            if (item != null)
            {
                item.MarkDone();
                FileManager.SaveTodos(_todoList, FileManager.TodosFilePath);
                Console.WriteLine("Задача отмечена как выполненная.");
            }
            else
            {
                Console.WriteLine("Задача с таким номером не найдена.");
            }
        }
    }
}