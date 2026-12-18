namespace TodoListApp;

public sealed class ProfileCommand : ICommand
{
    public bool Out { get; init; }

    public void Execute()
    {
        if (Out)
            AppInfo.SignOut();
        else
            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }
}
