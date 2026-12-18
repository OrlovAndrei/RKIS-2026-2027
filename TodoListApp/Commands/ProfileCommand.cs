internal sealed class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }

    public void Execute()
    {
        if (Profile.HasData)
        {
            Console.WriteLine(Profile.GetInfo());
            return;
        }

        if (!ConsoleInput.TryReadProfile(out string firstName, out string lastName, out int birthYear))
        {
            return;
        }

        Profile.SetInfo(firstName, lastName, birthYear);
        FileManager.SaveProfile(Profile, FileManager.ProfileFilePath);
        Console.WriteLine($"Добавлен пользователь {Profile.GetInfo()}");
    }
}
