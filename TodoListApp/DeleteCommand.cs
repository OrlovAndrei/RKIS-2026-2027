using System;

namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public DeleteCommand(TodoList todoList, int index)
        {
            TodoList = todoList;
            Index = index;
        }

        public void Execute()
        {
            if (Index < 1 || Index > TodoList.Count)
            {
                Console.WriteLine("Ошибка: Неверный номер задачи.");
                return;
            }

            TodoList.Delete(Index - 1);

            FileManager.SaveTodos(
                TodoList,
                FileManager.TodoFilePath
            );

            Console.WriteLine($"Задача {Index} удалена!");
        }
    }
}