
using System;

namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        private readonly bool _isTable;

        public ViewCommand(bool isTable = false)
        {
            _isTable = isTable;
        }

        public void Execute()
        {
            if (AppInfo.Todos.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            if (_isTable)
            {
                Console.WriteLine(
                    "{0,-5} {1,-15} {2}",
                    "№", "Статус", "Задача"
                );

                Console.WriteLine(new string('-', 60));
            }

            int index = 1;

            foreach (TodoItem item in AppInfo.Todos)
            {
                if (_isTable)
                {
                    Console.WriteLine(
                        "{0,-5} {1,-15} {2}",
                        index,
                        item.Status,
                        item.Text
                    );
                }
                else
                {
                    Console.WriteLine(
                        $"{index}. [{item.Status}] {item.Text}"
                    );
                }

                index++;
            }
        }

        public void Unexecute()
        {
            // Команда просмотра не изменяет данные.
        }
    }
}
