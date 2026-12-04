using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }
        public string NewText { get; set; }

        public UpdateCommand(
            TodoList todoList,
            int index,
            string newText)
        {
            TodoList = todoList;
            Index = index;
            NewText = newText;
        }

        public void Execute()
        {
            if (Index < 1 || Index > TodoList.Count)
            {
                Console.WriteLine("Ошибка: Неверный номер задачи.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewText))
            {
                Console.WriteLine("Ошибка: Новый текст задачи пуст.");
                return;
            }

            TodoItem item = TodoList.GetItem(Index - 1);

            if (item != null)
            {
                item.UpdateText(NewText);

                FileManager.SaveTodos(
                    TodoList,
                    FileManager.TodoFilePath
                );

                Console.WriteLine(
                    $"Задача {Index} успешно обновлена!"
                );
            }
        }
    }
}