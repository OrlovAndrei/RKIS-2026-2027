using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int TaskIndex { get; set; }
        public string NewText { get; set; } = "";
        public string FilePath { get; set; } = "";

        public UpdateCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            try
            {
                TodoItem item = TodoList[TaskIndex];
                string cleanText = NewText.Trim(' ', '"');

                if (string.IsNullOrWhiteSpace(cleanText))
                {
                    Console.WriteLine("Текст задачи не может быть пустым.");
                    return;
                }

                item.UpdateText(cleanText);

                if (!string.IsNullOrEmpty(FilePath))
                {
                    FileManager.SaveTodos(TodoList, FilePath);
                }
                Console.WriteLine($"Задача №{TaskIndex + 1} успешно обновлена.");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Задача с таким номером не найдена.");
            }
        }
    }
}
