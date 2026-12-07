namespace TodoListApp.Commands;

/// <summary>
/// Выход из текущего профиля. Главный цикл возвращает пользователя к выбору профиля.
/// </summary>
public class ProfileOutCommand : ICommand
{
    public void Execute()
    {
        // Выход выполняет главный цикл программы.
    }

    public void Unexecute()
    {
        // Выход из профиля не участвует в стеке отмен.
    }
}