using System;

namespace TodoListApp.Commands
{
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string NewText { get; set; }
        public bool WasExecuted { get; private set; }

        private string _oldText;

        public void Execute()
        {
            TodoItem item = AppInfo.Todos[Index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            if (_oldText == null)
            {
                _oldText = item.Text;
            }
            AppInfo.Todos.Update(Index, NewText);
            WasExecuted = true;
            Console.WriteLine("Задача обновлена");
        }

        public void Unexecute()
        {
            if (_oldText != null && AppInfo.Todos[Index] != null)
            {
                AppInfo.Todos.Update(Index, _oldText);
                Console.WriteLine("Обновление задачи отменено");
            }
        }
    }
}
