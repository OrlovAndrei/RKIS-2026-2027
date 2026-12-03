using System;

namespace TodoListApp
{
    public class ReadCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public ReadCommand(TodoList todoList, int index)
        {
            TodoList = todoList;
            Index = index;
        }

        public void Execute()
        {
            if (Index < 1 || Index > TodoList.Count)
            {
                Console.WriteLine(
                    "Ошибка: Укажите корректный номер задачи."
                );
                return;
            }

            TodoItem item = TodoList.GetItem(Index - 1);

            if (item != null)
            {
                Console.WriteLine(
                    $"\n--- Карточка задачи #{Index} ---"
                );

                Console.WriteLine(item.GetFullInfo());

                Console.WriteLine("-----------------------------");
            }
        }
    }
}