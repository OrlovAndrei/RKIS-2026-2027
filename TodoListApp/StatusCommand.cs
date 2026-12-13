
using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        private readonly TodoList _todoList;
        private readonly string _arg;

        public StatusCommand(TodoList todoList, string arg)
        {
            _todoList = todoList;
            _arg = arg;
        }

        public void Execute()
        {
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

            bool success = _todoList.SetStatus(id - 1, status);

            if (success)
            {
                FileManager.SaveTodos(
                    _todoList,
                    FileManager.TodosFilePath
                );

                Console.WriteLine("Статус задачи успешно изменён.");
            }
            else
            {
                Console.WriteLine("Задача с таким номером не найдена.");
            }
        }
    }
}
