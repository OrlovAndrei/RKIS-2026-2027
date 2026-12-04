using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        private string _oldText;
        private bool _executed;

        public int Index { get; set; }
        public string NewText { get; set; }

        public void Execute()
        {
            if (AppInfo.Todos == null)
                return;

            TodoItem item = AppInfo.Todos.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            string text = (NewText ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Новый текст не может быть пустым.");
                return;
            }

            if (!_executed)
            {
                _oldText = item.Text;
                _executed = true;
            }

            AppInfo.Todos.Update(Index, text);
            Console.WriteLine($"Задача {Index} обновлена.");
        }

        public void Unexecute()
        {
            if (AppInfo.Todos == null || !_executed)
                return;

            TodoItem item = AppInfo.Todos.GetItem(Index);
            if (item == null)
                return;

            AppInfo.Todos.Update(Index, _oldText);
            Console.WriteLine($"Отменено обновление задачи {Index}.");
        }
    }
}
