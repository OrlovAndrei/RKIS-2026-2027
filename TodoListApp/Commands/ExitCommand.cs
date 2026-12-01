namespace TodoListApp.Commands;

/// <summary>
/// Завершение работы приложения. Главный цикл проверяет тип команды.
/// </summary>
public class ExitCommand : ICommand
{
    public void Execute()
    {
        // Завершение выполняет главный цикл программы.
    }

    public void Unexecute()
    {
        // Завершение работы нельзя отменить.
    }
}