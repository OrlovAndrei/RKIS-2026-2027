namespace TodoList;
internal sealed class UnknownCommand : ICommand { public void Execute() => Console.WriteLine("Неизвестная команда или неверные аргументы. Введите help."); }
