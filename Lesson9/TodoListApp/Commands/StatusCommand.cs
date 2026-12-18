using System;

namespace TodoListApp.Commands
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus NewStatus { get; set; }
        public bool IsValid { get; set; } = true;
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            if (!IsValid)
            {
                Console.WriteLine("Неверный статус");
                return;
            }
            if (TodoList[Index] == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            TodoList.SetStatus(Index, NewStatus);
            Console.WriteLine($"Статус изменен на {NewStatus}");
        }
    }
}
