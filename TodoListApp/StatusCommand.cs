using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int TaskIndex { get; set; }
        public TodoStatus NewStatus { get; set; }
        public string FilePath { get; set; } = "";

        public StatusCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            if (!TodoList.SetStatus(TaskIndex, NewStatus))
            {
                Console.WriteLine("Задача с таким номером не найдена.");
                return;
            }

            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(TodoList, FilePath);
            }
            Console.WriteLine($"Статус задачи №{TaskIndex + 1} изменен на {NewStatus}.");
        }
    }
}
