
using System;

namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        private readonly TodoList _todoList;
        private readonly bool _isTable;

        public ViewCommand(TodoList todoList, bool isTable)
        {
            _todoList = todoList;
            _isTable = isTable;
        }

        public void Execute()
        {
            if (_todoList.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            Console.WriteLine();

            if (_isTable)
            {
                Console.WriteLine(
                    "{0,-5} | {1,-15} | {2}",
                    "ID", "Статус", "Задача"
                );

                Console.WriteLine(
                    "-----------------------------------------------"
                );
            }

            int index = 1;

            foreach (TodoItem item in _todoList)
            {
                if (_isTable)
                {
                    Console.WriteLine(
                        "{0,-5} | {1,-15} | {2}",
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

            Console.WriteLine();
        }
    }
}
