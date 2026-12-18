namespace TodoListApp;

public sealed class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }
    public required string FilePath { get; init; }

    public void Execute()
    {
        if (Profile.BirthYear == 0)
        {
            var profile = CommandInput.ReadProfile();
            FileManager.SaveProfile(profile, FilePath);
            Profile.FirstName = profile.FirstName;
            Profile.LastName = profile.LastName;
            Profile.BirthYear = profile.BirthYear;
        }

        Console.WriteLine(Profile.GetInfo());
    }
}
