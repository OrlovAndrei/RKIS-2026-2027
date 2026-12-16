public class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }
    public void Execute()
    {
        FileManager.SaveProfile(Profile, FileManager.ProfilePath);
        Console.WriteLine(Profile.GetInfo());
    }
}
