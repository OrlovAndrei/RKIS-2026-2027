using System;

namespace TodoListApp.Commands
{
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string NewText { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            item.UpdateText(NewText);
            Console.WriteLine("Задача обновлена");
        }
    }
}
