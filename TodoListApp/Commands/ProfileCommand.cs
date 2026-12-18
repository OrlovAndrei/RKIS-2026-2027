namespace TodoListApp;

public sealed class ProfileCommand : ICommand
{
    private Profile? previousProfile;
    private Profile? newProfile;

    public bool ChangesState => newProfile is not null;

    public void Execute()
    {
        if (AppInfo.CurrentProfile.BirthYear == 0)
        {
            newProfile ??= CommandInput.ReadProfile();
            previousProfile = AppInfo.CurrentProfile;
            AppInfo.ApplyProfileChange(newProfile);
        }

        Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }

    public void Unexecute() =>
        AppInfo.ApplyProfileChange(previousProfile ?? throw new InvalidOperationException());
}
