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
            if (TodoList.GetItem(Index) == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            TodoList.Update(Index, NewText);
            Console.WriteLine("Задача обновлена");
        }
    }
}
