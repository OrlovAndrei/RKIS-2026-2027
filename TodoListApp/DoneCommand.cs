using System;

namespace TodoListApp
{
    public class DoneCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public DoneCommand(TodoList todoList, int index)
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

            TodoItem item = TodoList.GetItem(Index - 1);

            if (item != null)
            {
                item.MarkDone();

                FileManager.SaveTodos(
                    TodoList,
                    FileManager.TodoFilePath
                );

                Console.WriteLine(
                    $"Задача {Index} отмечена как выполненная!"
                );
            }
        }
    }
}