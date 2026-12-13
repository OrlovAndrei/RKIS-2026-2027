using System;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        private readonly TodoList _todoList;
        private readonly string _text;

        public AddCommand(TodoList todoList, string text)
        {
            _todoList = todoList;
            _text = text;
        }

        public void Execute()
        {
            string taskText = _text;
            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.Write("Введите текст задачи: ");
                taskText = Console.ReadLine() ?? "";
            }

            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            _todoList.Add(new TodoItem(taskText.Trim()));
            FileManager.SaveTodos(_todoList, FileManager.TodosFilePath);
            Console.WriteLine("Задача добавлена.");
        }
    }
}