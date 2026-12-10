using System;

namespace TodoListApp
{
    class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string Text { get; set; } = "";
        public TodoList TodoList { get; set; }

        public UpdateCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoItem? item = TodoList.GetItem(Index - 1);

            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Text))
            {
                Console.WriteLine("Текст не может быть пустым.");
                return;
            }

            item.UpdateText(Text);

            Console.WriteLine("Задача обновлена!");
        }
    }
}