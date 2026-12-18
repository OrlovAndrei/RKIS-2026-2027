namespace TodoList;
internal sealed class ProfileCommand : ICommand
{
    public bool Logout { get; init; }
    public void Execute()
    {
        if (Logout) { AppInfo.CurrentProfileId = null; AppInfo.UndoStack.Clear(); AppInfo.RedoStack.Clear(); Console.WriteLine("Вы вышли из профиля."); }
        else Console.WriteLine(AppInfo.CurrentProfile?.GetInfo() ?? "Профиль не выбран.");
    }
}
