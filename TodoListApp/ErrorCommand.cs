using System;

namespace TodoListApp
{
    // Команда-сообщение: выводит текст ошибки (неизвестная команда, неверный формат)
    internal class ErrorCommand : ICommand
    {
        public string Message { get; set; }

        public void Execute()
        {
            Console.WriteLine(Message);
        }
    }
}
