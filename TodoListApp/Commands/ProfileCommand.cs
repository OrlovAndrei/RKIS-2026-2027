namespace TodoListApp.Commands;

public sealed class ProfileCommand : ICommand
{
    public Profile Profile { get; }

    public ProfileCommand(Profile profile)
    {
        Profile = profile;
    }

    public void Execute()
    {
        FileManager.SaveProfile(Profile, FileManager.ProfileFilePath);
        Console.WriteLine(Profile.GetInfo());
    }
}
