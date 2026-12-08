using System;

namespace TodoListApp
{
    internal class StatusCommand : ICommand
    {
        private const string TaskNotFoundMessage = "Ошибка. Задачи с таким индексом нет.";

        public TodoList TodoList { get; set; }
        public string TodoFilePath { get; set; }
        public int Index { get; set; }
        public TodoStatus Status { get; set; }

        public void Execute()
        {
            if (Index < 0 || Index >= TodoList.Count)
            {
                Console.WriteLine(TaskNotFoundMessage);
                return;
            }

            TodoList.SetStatus(Index, Status);
            FileManager.SaveTodos(TodoList, TodoFilePath);
        }
    }
}
